using System.ComponentModel.DataAnnotations;

namespace Mango.Services.CuponAPI.Model
{
    public class Coupon
    {
        [Key]
        public int CouponId {  get; set; }
        [Required]
        public string CouponCode { get; set; } = null!;
        [Required]
        public double DiscountAmount { get; set; }
        public int MinAmount { get; set; }

    }

    public class CouponTest
    {
        [Key]
        public int CouponTestId { get; set; }
        [Required]
        public string CouponCode { get; set; } = null!;
        [Required]
        public double DiscountAmount { get; set; }
        public int MinAmount { get; set; }

    }
}