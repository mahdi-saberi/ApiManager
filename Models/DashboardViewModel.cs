namespace ApiManager.Models
{
    public class DashboardViewModel
    {
        public List<Order> Orders { get; set; } = new List<Order>();
        public DashboardStats Stats { get; set; } = new DashboardStats();
        public List<StatusCount> StatusCounts { get; set; } = new List<StatusCount>();
    }

    public class DashboardStats
    {
        public int TotalOrders { get; set; }
        public int OrderReceived { get; set; }
        public int InProgress { get; set; }
        public int PendingActionRequired { get; set; }
        public int Completed { get; set; }
    }

    public class StatusCount
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
        public string Color { get; set; } = string.Empty;
    }
}
