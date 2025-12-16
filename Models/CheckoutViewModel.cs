using System.ComponentModel.DataAnnotations;

namespace BgFitStore.Models
{
    public class CheckoutViewModel
    {
        // 1. Delivery Details
        [Required(ErrorMessage = "Full Name is required.")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Address Line 1 is required.")]
        public string AddressLine1 { get; set; }
        
        public string AddressLine2 { get; set; }

        [Required(ErrorMessage = "City is required.")]
        public string City { get; set; }

        [Required(ErrorMessage = "PIN Code is required.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "PIN Code must be 6 digits.")]
        public string PinCode { get; set; }

        [Required(ErrorMessage = "Mobile Number is required.")]
        [Phone(ErrorMessage = "Invalid Mobile Number.")]
        public string PhoneNumber { get; set; }

        // 2. Summary details (passed from Cart Controller)
        public List<CartItem> Items { get; set; }
        public int OrderTotal { get; set; }
        
        // 3. Payment ID (populated after payment success)
        public string PaymentId { get; set; }
    }
}