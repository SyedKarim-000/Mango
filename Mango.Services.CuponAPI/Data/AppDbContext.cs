using Mango.Services.CuponAPI.Model;
using Microsoft.EntityFrameworkCore;

namespace Mango.Services.CuponAPI.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { 
        
        }

        public DbSet<Coupon> Coupons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Coupon>().HasData(new Coupon
            {
                CouponCode="10010",
                CouponId=1,
                DiscountAmount=200.5,
                MinAmount=2000
            });
            modelBuilder.Entity<Coupon>().HasData(new Coupon
            {
                CouponCode = "10020",
                CouponId = 2,
                DiscountAmount = 100.5,
                MinAmount = 1000
            });
        }
    }
}
