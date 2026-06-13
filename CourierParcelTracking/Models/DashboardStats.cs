namespace CourierParcelTracking.Models
{
    public class DashboardStats
    {
        public int TotalParcels { get; set; }
        public int DeliveredCount { get; set; }
        public int PendingCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
