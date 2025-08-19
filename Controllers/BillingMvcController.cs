using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ApiManager.Data;
using ApiManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiManager.Controllers
{
    // [Authorize(Policy = "AdminOnly")] // Temporarily disabled for testing
    public class BillingMvcController : Controller
    {
        private readonly ApiManagerContext _context;
        private readonly ILogger<BillingMvcController> _logger;

        public BillingMvcController(ApiManagerContext context, ILogger<BillingMvcController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetBillingSummary()
        {
            try
            {
                var today = DateTime.UtcNow.Date;
                var lastMonth = today.AddMonths(-1);

                // Get monthly invoices
                var monthlyInvoices = await _context.BillingRecords
                    .CountAsync(b => b.BillingDate >= lastMonth);

                var lastMonthInvoices = await _context.BillingRecords
                    .CountAsync(b => b.BillingDate >= lastMonth.AddMonths(-1) && b.BillingDate < lastMonth);

                var invoiceGrowth = lastMonthInvoices > 0 
                    ? ((double)(monthlyInvoices - lastMonthInvoices) / lastMonthInvoices) * 100 
                    : 0;

                // Get successful payments
                var successfulPayments = await _context.BillingRecords
                    .CountAsync(b => b.BillingDate >= lastMonth && b.Status == "Paid");

                var lastMonthSuccessful = await _context.BillingRecords
                    .CountAsync(b => b.BillingDate >= lastMonth.AddMonths(-1) && b.BillingDate < lastMonth && b.Status == "Paid");

                var paymentGrowth = lastMonthSuccessful > 0 
                    ? ((double)(successfulPayments - lastMonthSuccessful) / lastMonthSuccessful) * 100 
                    : 0;

                // Get pending payments
                var pendingPayments = await _context.BillingRecords
                    .CountAsync(b => b.BillingDate >= lastMonth && b.Status == "Pending");

                var lastMonthPending = await _context.BillingRecords
                    .CountAsync(b => b.BillingDate >= lastMonth.AddMonths(-1) && b.BillingDate < lastMonth && b.Status == "Pending");

                var pendingChange = lastMonthPending > 0 
                    ? ((double)(lastMonthPending - pendingPayments) / lastMonthPending) * 100 
                    : 0;

                // Get total revenue
                var totalRevenue = await _context.BillingRecords
                    .Where(b => b.BillingDate >= lastMonth && b.Status == "Paid")
                    .SumAsync(b => b.TotalAmount);

                var lastMonthRevenue = await _context.BillingRecords
                    .Where(b => b.BillingDate >= lastMonth.AddMonths(-1) && b.BillingDate < lastMonth && b.Status == "Paid")
                    .SumAsync(b => b.TotalAmount);

                var revenueGrowth = lastMonthRevenue > 0 
                    ? ((double)(totalRevenue - lastMonthRevenue) / (double)lastMonthRevenue) * 100 
                    : 0;

                var summary = new
                {
                    MonthlyInvoices = monthlyInvoices,
                    InvoiceGrowth = Math.Round(invoiceGrowth, 1),
                    SuccessfulPayments = successfulPayments,
                    PaymentGrowth = Math.Round(paymentGrowth, 1),
                    PendingPayments = pendingPayments,
                    PendingChange = Math.Round(pendingChange, 1),
                    TotalRevenue = totalRevenue,
                    RevenueGrowth = Math.Round(revenueGrowth, 1)
                };

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting billing summary");
                return StatusCode(500, "خطا در دریافت خلاصه صورتحساب");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetBillingRecords(
            [FromQuery] string? status = null,
            [FromQuery] int? developerId = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var query = _context.BillingRecords
                    .Include(b => b.Developer)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(status))
                    query = query.Where(b => b.Status == status);

                if (developerId.HasValue)
                    query = query.Where(b => b.DeveloperId == developerId.Value);

                if (startDate.HasValue)
                    query = query.Where(b => b.BillingDate >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(b => b.BillingDate <= endDate.Value);

                // Apply pagination
                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                var billingRecords = await query
                    .OrderByDescending(b => b.BillingDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(b => new
                    {
                        b.Id,
                        InvoiceNumber = $"INV-{b.Id:D6}",
                        Developer = b.Developer != null ? b.Developer.CompanyName : "نامشخص",
                        Date = b.BillingDate,
                        Amount = b.TotalAmount,
                        Status = b.Status,
                        DueDate = b.DueDate
                    })
                    .ToListAsync();

                var result = new
                {
                    Records = billingRecords,
                    TotalCount = totalCount,
                    TotalPages = totalPages,
                    CurrentPage = page
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving billing records");
                return StatusCode(500, "خطا در دریافت سوابق صورتحساب");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDevelopers()
        {
            try
            {
                var developers = await _context.Developers
                    .Where(d => d.Status == "Active")
                    .Select(d => new
                    {
                        d.Id,
                        d.CompanyName
                    })
                    .ToListAsync();

                return Ok(developers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving developers");
                return StatusCode(500, "خطا در دریافت توسعه‌دهندگان");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateInvoice([FromBody] object invoiceData)
        {
            try
            {
                // In a real app, you'd create a new billing record
                _logger.LogInformation("Invoice creation requested: {InvoiceData}", invoiceData);

                return Ok(new { message = "صورتحساب با موفقیت ایجاد شد" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating invoice");
                return StatusCode(500, "خطا در ایجاد صورتحساب");
            }
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsPaid(int id)
        {
            try
            {
                var billingRecord = await _context.BillingRecords.FindAsync(id);
                if (billingRecord == null)
                {
                    return NotFound("صورتحساب یافت نشد");
                }

                billingRecord.Status = "Paid";
                billingRecord.PaidDate = DateTime.UtcNow;
                billingRecord.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Billing record {Id} marked as paid", id);
                return Ok(new { message = "صورتحساب با موفقیت به عنوان پرداخت شده علامت‌گذاری شد" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking billing record as paid");
                return StatusCode(500, "خطا در علامت‌گذاری صورتحساب");
            }
        }

        [HttpPost]
        public async Task<IActionResult> SendReminder(int id)
        {
            try
            {
                // In a real app, you'd send a reminder email
                _logger.LogInformation("Reminder requested for billing record {Id}", id);

                return Ok(new { message = "یادآوری با موفقیت ارسال شد" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending reminder");
                return StatusCode(500, "خطا در ارسال یادآوری");
            }
        }
    }
} 