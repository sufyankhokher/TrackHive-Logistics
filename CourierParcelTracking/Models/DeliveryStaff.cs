using System.ComponentModel.DataAnnotations;

namespace CourierParcelTracking.Models
{
    public class DeliveryStaff
    {
        public int StaffID { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Area is required")]
        public string Area { get; set; }
        public bool IsActive { get; set; }
    }
}
