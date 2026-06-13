using System.Collections.Generic;

namespace CourierParcelTracking.Models
{
    public class TrackResultViewModel
    {
        public string TrackingNumber { get; set; }
        public string ErrorMessage { get; set; }
        public Parcel Parcel { get; set; }
        public List<ParcelStatusLog> StatusHistory { get; set; }
    }
}
