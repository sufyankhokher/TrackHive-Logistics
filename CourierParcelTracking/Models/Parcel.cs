using System;

namespace CourierParcelTracking.Models
{
    public class Parcel
    {
        public int ParcelID { get; set; }
        public string TrackingNumber { get; set; }
        public int SenderID { get; set; }
        public int ReceiverID { get; set; }
        public string SenderName { get; set; }
        public string ReceiverName { get; set; }
        public decimal WeightKG { get; set; }
        public string Description { get; set; }
        public decimal Charges { get; set; }
        public DateTime RegisteredAt { get; set; }
        public int RegisteredBy { get; set; }
        public string CurrentStatus { get; set; }
        public string CurrentLocation { get; set; }
    }
}
