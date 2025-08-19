// API Manager Dashboard JavaScript

// Global variables
let dashboardCharts = {};
let refreshIntervals = {};

// Utility functions
function formatNumber(num) {
    return new Intl.NumberFormat('fa-IR').format(num);
}

function formatCurrency(amount) {
    return new Intl.NumberFormat('fa-IR', {
        style: 'currency',
        currency: 'IRR'
    }).format(amount);
}

function formatDate(date) {
    return new Intl.DateTimeFormat('fa-IR', {
        year: 'numeric',
        month: 'long',
        day: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
    }).format(new Date(date));
}

function showLoading(element) {
    element.innerHTML = '<span class="loading-spinner me-2"></span>در حال بارگذاری...';
    element.disabled = true;
}

function hideLoading(element, originalText) {
    element.innerHTML = originalText;
    element.disabled = false;
}

function showNotification(message, type = 'info') {
    const alertDiv = document.createElement('div');
    alertDiv.className = `alert alert-${type} alert-dismissible fade show`;
    alertDiv.innerHTML = `
        ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;
    
    const container = document.querySelector('.container-fluid');
    container.insertBefore(alertDiv, container.firstChild);
    
    // Auto dismiss after 5 seconds
    setTimeout(() => {
        if (alertDiv.parentNode) {
            alertDiv.remove();
        }
    }, 5000);
}

// Dashboard functionality
class Dashboard {
    constructor() {
        this.initialize();
    }

    initialize() {
        this.loadDashboardData();
        this.initializeCharts();
        this.setupEventListeners();
        this.startAutoRefresh();
    }

    async loadDashboardData() {
        try {
            const response = await fetch('/Dashboard/GetDashboardStats');
            if (response.ok) {
                const data = await response.json();
                this.updateDashboardStats(data);
            } else {
                throw new Error('خطا در دریافت آمار داشبورد');
            }
        } catch (error) {
            console.error('Error loading dashboard data:', error);
            showNotification('خطا در بارگذاری آمار داشبورد', 'danger');
        }
    }

    updateDashboardStats(data) {
        // Update statistics cards
        document.getElementById('totalApis').textContent = formatNumber(data.TotalApis || 0);
        document.getElementById('activeDevelopers').textContent = formatNumber(data.ActiveDevelopers || 0);
        document.getElementById('todayRequests').textContent = formatNumber(data.TodayRequests || 0);
        document.getElementById('monthlyRevenue').textContent = formatCurrency(data.MonthlyRevenue || 0);
        document.getElementById('todayErrors').textContent = formatNumber(data.TodayErrors || 0);
        document.getElementById('activeApiKeys').textContent = formatNumber(data.ActiveApiKeys || 0);

        // Update growth indicators
        this.updateGrowthIndicator('apiGrowth', data.KeyGrowth || 0);
        this.updateGrowthIndicator('developerGrowth', data.RequestGrowth || 0);
        this.updateGrowthIndicator('requestGrowth', data.RequestGrowth || 0);
        this.updateGrowthIndicator('revenueGrowth', data.RevenueGrowth || 0);
        this.updateGrowthIndicator('errorReduction', data.ErrorReduction || 0);
        this.updateGrowthIndicator('keyGrowth', data.KeyGrowth || 0);
    }

    updateGrowthIndicator(elementId, value) {
        const element = document.getElementById(elementId);
        if (element) {
            element.textContent = `${value}%`;
            element.parentElement.className = `card-change ${value >= 0 ? 'positive' : 'negative'}`;
        }
    }

    initializeCharts() {
        this.initializeApiRequestsChart();
        this.initializeRequestsDistributionChart();
    }

    initializeApiRequestsChart() {
        const ctx = document.getElementById('apiRequestsChart');
        if (!ctx) return;

        dashboardCharts.apiRequests = new Chart(ctx, {
            type: 'line',
            data: {
                labels: ['00:00', '04:00', '08:00', '12:00', '16:00', '20:00'],
                datasets: [{
                    label: 'درخواست‌ها',
                    data: [120, 190, 300, 500, 200, 300],
                    borderColor: '#2563eb',
                    backgroundColor: 'rgba(37, 99, 235, 0.1)',
                    tension: 0.4,
                    fill: true
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        display: false
                    },
                    tooltip: {
                        mode: 'index',
                        intersect: false,
                        callbacks: {
                            label: function(context) {
                                return `درخواست‌ها: ${formatNumber(context.parsed.y)}`;
                            }
                        }
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        ticks: {
                            callback: function(value) {
                                return formatNumber(value);
                            }
                        }
                    }
                },
                interaction: {
                    mode: 'nearest',
                    axis: 'x',
                    intersect: false
                }
            }
        });
    }

    initializeRequestsDistributionChart() {
        const ctx = document.getElementById('requestsDistributionChart');
        if (!ctx) return;

        dashboardCharts.requestsDistribution = new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: ['موفق', 'خطا', 'در انتظار'],
                datasets: [{
                    data: [70, 20, 10],
                    backgroundColor: ['#059669', '#dc2626', '#d97706'],
                    borderWidth: 0
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        position: 'bottom',
                        labels: {
                            usePointStyle: true,
                            padding: 20
                        }
                    },
                    tooltip: {
                        callbacks: {
                            label: function(context) {
                                return `${context.label}: ${context.parsed}%`;
                            }
                        }
                    }
                }
            }
        });
    }

    setupEventListeners() {
        // Chart period selector
        const chartPeriod = document.getElementById('chartPeriod');
        if (chartPeriod) {
            chartPeriod.addEventListener('change', (e) => {
                this.updateChartData(e.target.value);
            });
        }

        // Refresh button
        const refreshBtn = document.querySelector('button[onclick="refreshDashboard()"]');
        if (refreshBtn) {
            refreshBtn.addEventListener('click', (e) => {
                e.preventDefault();
                this.refreshDashboard();
            });
        }
    }

    async updateChartData(period) {
        try {
            // Simulate loading different chart data based on period
            const data = await this.fetchChartData(period);
            this.updateCharts(data);
        } catch (error) {
            console.error('Error updating chart data:', error);
        }
    }

    async fetchChartData(period) {
        // Simulate API call for chart data
        await new Promise(resolve => setTimeout(resolve, 500));
        
        const data = {
            '24h': {
                labels: ['00:00', '04:00', '08:00', '12:00', '16:00', '20:00'],
                data: [120, 190, 300, 500, 200, 300]
            },
            '7d': {
                labels: ['شنبه', 'یکشنبه', 'دوشنبه', 'سه‌شنبه', 'چهارشنبه', 'پنج‌شنبه', 'جمعه'],
                data: [1200, 1900, 3000, 5000, 2000, 3000, 1800]
            },
            '30d': {
                labels: ['هفته 1', 'هفته 2', 'هفته 3', 'هفته 4'],
                data: [8500, 12000, 9800, 11500]
            }
        };
        
        return data[period] || data['24h'];
    }

    updateCharts(data) {
        if (dashboardCharts.apiRequests) {
            dashboardCharts.apiRequests.data.labels = data.labels;
            dashboardCharts.apiRequests.data.datasets[0].data = data.data;
            dashboardCharts.apiRequests.update();
        }
    }

    async refreshDashboard() {
        const refreshBtn = document.querySelector('button[onclick="refreshDashboard()"]');
        const originalText = refreshBtn.innerHTML;
        
        showLoading(refreshBtn);
        
        try {
            await this.loadDashboardData();
            this.loadRecentActivity();
            this.loadTopApis();
            showNotification('داشبورد با موفقیت بروزرسانی شد', 'success');
        } catch (error) {
            showNotification('خطا در بروزرسانی داشبورد', 'danger');
        } finally {
            hideLoading(refreshBtn, originalText);
        }
    }

    async loadRecentActivity() {
        try {
            const response = await fetch('/Dashboard/GetRecentActivity');
            if (response.ok) {
                const data = await response.json();
                this.updateRecentActivityTable(data);
            }
        } catch (error) {
            console.error('Error loading recent activity:', error);
        }
    }

    updateRecentActivityTable(data) {
        const table = document.getElementById('recentActivityTable');
        if (!table) return;

        table.innerHTML = data.map(item => `
            <tr>
                <td>${item.Action}</td>
                <td>${item.User}</td>
                <td>${formatDate(item.Time)}</td>
                <td><span class="status-badge ${item.Status === 'Success' ? 'active' : 'suspended'}">${item.Status}</span></td>
            </tr>
        `).join('');
    }

    async loadTopApis() {
        try {
            const response = await fetch('/Dashboard/GetTopApis');
            if (response.ok) {
                const data = await response.json();
                this.updateTopApisTable(data);
            }
        } catch (error) {
            console.error('Error loading top APIs:', error);
        }
    }

    updateTopApisTable(data) {
        const table = document.getElementById('topApisTable');
        if (!table) return;

        table.innerHTML = data.map((item, index) => `
            <tr>
                <td>${item.ApiName}</td>
                <td>${formatNumber(item.RequestCount)}</td>
                <td>${formatCurrency(item.Revenue)}</td>
                <td><span class="badge bg-${index === 0 ? 'warning' : index === 1 ? 'secondary' : 'info'}">${index + 1}</span></td>
            </tr>
        `).join('');
    }

    startAutoRefresh() {
        // Refresh dashboard every 30 seconds
        refreshIntervals.dashboard = setInterval(() => {
            this.loadDashboardData();
        }, 30000);
    }

    stopAutoRefresh() {
        Object.values(refreshIntervals).forEach(interval => {
            clearInterval(interval);
        });
    }
}

// Customer Portal functionality
class CustomerPortal {
    constructor() {
        this.initialize();
    }

    initialize() {
        this.loadCustomerData();
        this.initializeCharts();
        this.setupEventListeners();
        this.startAutoRefresh();
    }

    async loadCustomerData() {
        try {
            const [stats, apis, keys, billing] = await Promise.all([
                this.fetchCustomerStats(),
                this.fetchCustomerApis(),
                this.fetchCustomerApiKeys(),
                this.fetchCustomerBilling()
            ]);

            this.updateCustomerStats(stats);
            this.updateCustomerApis(apis);
            this.updateApiKeys(keys);
            this.updateBilling(billing);
        } catch (error) {
            console.error('Error loading customer data:', error);
            showNotification('خطا در بارگذاری اطلاعات مشتری', 'danger');
        }
    }

    async fetchCustomerStats() {
        const response = await fetch('/CustomerPortal/GetCustomerStats');
        return response.ok ? response.json() : null;
    }

    async fetchCustomerApis() {
        const response = await fetch('/CustomerPortal/GetCustomerApis');
        return response.ok ? response.json() : null;
    }

    async fetchCustomerApiKeys() {
        const response = await fetch('/CustomerPortal/GetCustomerApiKeys');
        return response.ok ? response.json() : null;
    }

    async fetchCustomerBilling() {
        const response = await fetch('/CustomerPortal/GetCustomerBilling');
        return response.ok ? response.json() : null;
    }

    updateCustomerStats(stats) {
        if (!stats) return;

        document.getElementById('activeApis').textContent = stats.ActiveApis || 0;
        document.getElementById('monthlyRequests').textContent = formatNumber(stats.MonthlyRequests || 0);
        document.getElementById('monthlyCost').textContent = formatCurrency(stats.MonthlyCost || 0);
        document.getElementById('activeKeys').textContent = stats.ActiveKeys || 0;

        // Update growth indicators
        this.updateGrowthIndicator('requestGrowth', stats.RequestGrowth || 0);
        this.updateGrowthIndicator('costReduction', stats.CostReduction || 0);
    }

    updateCustomerApis(apis) {
        if (!apis) return;

        const table = document.getElementById('myApisTable');
        if (!table) return;

        table.innerHTML = apis.map(api => `
            <tr>
                <td>
                    <div class="d-flex align-items-center">
                        <div class="bg-primary rounded-circle p-2 me-2">
                            <i class="fas fa-code text-white"></i>
                        </div>
                        <div>
                            <div class="fw-bold">${api.Name}</div>
                            <small class="text-muted">v${api.Version}</small>
                        </div>
                    </div>
                </td>
                <td><span class="status-badge ${api.Status === 'Active' ? 'active' : 'suspended'}">${api.Status}</span></td>
                <td>${formatNumber(api.TodayRequests)}</td>
                <td>${formatCurrency(api.TodayCost)}</td>
                <td>
                    <div class="btn-group btn-group-sm">
                        <button class="btn btn-outline-primary" onclick="viewApiDetails(${api.Id})">
                            <i class="fas fa-eye"></i>
                        </button>
                        <button class="btn btn-outline-warning" onclick="editApi(${api.Id})">
                            <i class="fas fa-edit"></i>
                        </button>
                    </div>
                </td>
            </tr>
        `).join('');
    }

    updateApiKeys(keys) {
        if (!keys) return;

        const table = document.getElementById('apiKeysTable');
        if (!table) return;

        table.innerHTML = keys.map(key => `
            <tr>
                <td>${key.Name}</td>
                <td>
                    <code class="bg-light px-2 py-1 rounded">${key.Key}</code>
                    <button class="btn btn-sm btn-outline-secondary ms-2" onclick="copyToClipboard('${key.FullKey}')">
                        <i class="fas fa-copy"></i>
                    </button>
                </td>
                <td><span class="status-badge ${key.Status === 'Active' ? 'active' : 'suspended'}">${key.Status}</span></td>
                <td>${key.ExpiresAt ? formatDate(key.ExpiresAt) : 'بدون انقضا'}</td>
                <td>
                    <div class="btn-group btn-group-sm">
                        <button class="btn btn-outline-warning" onclick="regenerateKey(${key.Id})">
                            <i class="fas fa-sync-alt"></i>
                        </button>
                        <button class="btn btn-outline-danger" onclick="revokeKey(${key.Id})">
                            <i class="fas fa-ban"></i>
                        </button>
                    </div>
                </td>
            </tr>
        `).join('');
    }

    updateBilling(billing) {
        if (!billing) return;

        const table = document.getElementById('billingTable');
        if (!table) return;

        table.innerHTML = billing.map(bill => `
            <tr>
                <td>${bill.InvoiceNumber}</td>
                <td>${formatCurrency(bill.Amount)}</td>
                <td><span class="status-badge ${bill.Status === 'Paid' ? 'active' : 'suspended'}">${bill.Status}</span></td>
                <td>${formatDate(bill.BillingDate)}</td>
            </tr>
        `).join('');
    }

    initializeCharts() {
        this.initializeDailyUsageChart();
        this.initializeMonthlyCostChart();
    }

    initializeDailyUsageChart() {
        const ctx = document.getElementById('dailyUsageChart');
        if (!ctx) return;

        dashboardCharts.dailyUsage = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: ['شنبه', 'یکشنبه', 'دوشنبه', 'سه‌شنبه', 'چهارشنبه', 'پنج‌شنبه', 'جمعه'],
                datasets: [{
                    label: 'درخواست‌ها',
                    data: [1200, 1900, 3000, 5000, 2000, 3000, 1800],
                    backgroundColor: '#2563eb'
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        display: false
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        ticks: {
                            callback: function(value) {
                                return formatNumber(value);
                            }
                        }
                    }
                }
            }
        });
    }

    initializeMonthlyCostChart() {
        const ctx = document.getElementById('monthlyCostChart');
        if (!ctx) return;

        dashboardCharts.monthlyCost = new Chart(ctx, {
            type: 'line',
            data: {
                labels: ['فروردین', 'اردیبهشت', 'خرداد', 'تیر', 'مرداد', 'شهریور'],
                datasets: [{
                    label: 'هزینه (هزار تومان)',
                    data: [85, 92, 105, 98, 112, 125],
                    borderColor: '#059669',
                    backgroundColor: 'rgba(5, 150, 105, 0.1)',
                    tension: 0.4,
                    fill: true
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        display: false
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        ticks: {
                            callback: function(value) {
                                return formatNumber(value);
                            }
                        }
                    }
                }
            }
        });
    }

    setupEventListeners() {
        // Refresh button
        const refreshBtn = document.querySelector('button[onclick="refreshApis()"]');
        if (refreshBtn) {
            refreshBtn.addEventListener('click', (e) => {
                e.preventDefault();
                this.refreshCustomerData();
            });
        }
    }

    async refreshCustomerData() {
        const refreshBtn = document.querySelector('button[onclick="refreshApis()"]');
        const originalText = refreshBtn.innerHTML;
        
        showLoading(refreshBtn);
        
        try {
            await this.loadCustomerData();
            showNotification('اطلاعات با موفقیت بروزرسانی شد', 'success');
        } catch (error) {
            showNotification('خطا در بروزرسانی اطلاعات', 'danger');
        } finally {
            hideLoading(refreshBtn, originalText);
        }
    }

    startAutoRefresh() {
        // Refresh customer data every minute
        refreshIntervals.customer = setInterval(() => {
            this.loadCustomerData();
        }, 60000);
    }
}

// Initialize dashboard when DOM is loaded
document.addEventListener('DOMContentLoaded', function() {
    // Check if we're on dashboard page
    if (document.querySelector('.dashboard-card')) {
        new Dashboard();
    }
    
    // Check if we're on customer portal page
    if (document.querySelector('#myApisTable')) {
        new CustomerPortal();
    }
});

// Global functions for onclick handlers
function refreshDashboard() {
    if (window.dashboardInstance) {
        window.dashboardInstance.refreshDashboard();
    }
}

function refreshApis() {
    if (window.customerPortalInstance) {
        window.customerPortalInstance.refreshCustomerData();
    }
}

function createNewApiKey() {
    const modal = new bootstrap.Modal(document.getElementById('createApiKeyModal'));
    modal.show();
}

function submitApiKey() {
    // Simulate API key creation
    showNotification('کلید API جدید با موفقیت ایجاد شد!', 'success');
    const modal = bootstrap.Modal.getInstance(document.getElementById('createApiKeyModal'));
    modal.hide();
    
    // Refresh the API keys table
    if (window.customerPortalInstance) {
        window.customerPortalInstance.loadCustomerData();
    }
}

function copyToClipboard(text) {
    navigator.clipboard.writeText(text).then(() => {
        showNotification('کلید در کلیپ‌بورد کپی شد!', 'success');
    }).catch(() => {
        showNotification('خطا در کپی کردن کلید', 'danger');
    });
}

function regenerateKey(id) {
    if (confirm('آیا مطمئن هستید که می‌خواهید این کلید را مجدداً تولید کنید؟')) {
        showNotification('کلید با موفقیت مجدداً تولید شد!', 'success');
        if (window.customerPortalInstance) {
            window.customerPortalInstance.loadCustomerData();
        }
    }
}

function revokeKey(id) {
    if (confirm('آیا مطمئن هستید که می‌خواهید این کلید را لغو کنید؟')) {
        showNotification('کلید با موفقیت لغو شد!', 'success');
        if (window.customerPortalInstance) {
            window.customerPortalInstance.loadCustomerData();
        }
    }
}

// Navigation functions
function showApiDocumentation() {
    window.open('/swagger', '_blank');
}

function contactSupport() {
    window.location.href = '/Support';
}

function viewAnalytics() {
    window.location.href = '/Analytics';
}

function viewApiDetails(id) {
    window.location.href = `/ApiDefinitions/Details/${id}`;
}

function editApi(id) {
    window.location.href = `/ApiDefinitions/Edit/${id}`;
}

function createNewApi() {
    window.location.href = '/ApiDefinitions/Create';
}

function inviteDeveloper() {
    window.location.href = '/Developers/Create';
}

function generateReport() {
    showNotification('در حال تولید گزارش ماهانه...', 'info');
}

function systemBackup() {
    showNotification('در حال شروع پشتیبان‌گیری...', 'info');
}

// Cleanup on page unload
window.addEventListener('beforeunload', function() {
    if (window.dashboardInstance) {
        window.dashboardInstance.stopAutoRefresh();
    }
    if (window.customerPortalInstance) {
        window.customerPortalInstance.stopAutoRefresh();
    }
});
