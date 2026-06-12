using System.ComponentModel.DataAnnotations;

namespace eCommerceCartFunc_API.Models
{
    public class AddToCartReq
    {
        [Required]
        public string ProductCode { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}
