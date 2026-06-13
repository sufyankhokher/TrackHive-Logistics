using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CourierParcelTracking.Models
{
    public class ParcelRegisterViewModel
    {
        [Required]
        [Display(Name = "Sender")]
        public int SenderID { get; set; }

        [Required]
        [Display(Name = "Receiver")]
        public int ReceiverID { get; set; }

        [Required]
        [Range(0.01, 10000)]
        public decimal WeightKG { get; set; }

        public string Description { get; set; }

        [Required]
        [Range(0, 1000000)]
        public decimal Charges { get; set; }

        public List<Customer> Customers { get; set; }
    }
}
