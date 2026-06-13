using System;

namespace CourierParcelTracking.Models
{
    public class ParcelStatusLog
    {
        public int LogID { get; set; }
        public int ParcelID { get; set; }
        public string Status { get; set; }
        public string Location { get; set; }
        public string Remarks { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
        public string UpdatedByName { get; set; }
    }
}
