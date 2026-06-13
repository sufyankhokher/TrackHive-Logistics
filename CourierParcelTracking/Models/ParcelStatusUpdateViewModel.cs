using System.ComponentModel.DataAnnotations;

namespace CourierParcelTracking.Models
{
    public class ParcelStatusUpdateViewModel
    {
        public int ParcelID { get; set; }
        public string TrackingNumber { get; set; }
        public string SenderName { get; set; }
        public string ReceiverName { get; set; }
        public string CurrentStatus { get; set; }

        [Required]
        public string Status { get; set; }

        [Required]
        public string Location { get; set; }

        public string Remarks { get; set; }
    }
}
