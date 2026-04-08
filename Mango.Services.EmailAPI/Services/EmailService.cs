using Mango.Services.EmailAPI.Data;
using Mango.Services.EmailAPI.Models;
using Mango.Services.EmailAPI.Models.Dto;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace Mango.Services.EmailAPI.Services
{
    public class EmailService : IEmailService
    {
        private DbContextOptions<AppDbContext> _dbOptions;
        public EmailService(DbContextOptions<AppDbContext> dbOptions)
        {
            _dbOptions = dbOptions;
        }

        public DbContextOptions<AppDbContext> Options { get; }

        public async Task EmailCartAndLog(CartDto cartDto)
        {
            StringBuilder message = new StringBuilder();
            message.AppendLine("<br> Cart Email Received.");
            message.AppendLine("<br> Total " + cartDto.CartHeader.CartTotal);
            message.AppendLine("</br>");
            message.AppendLine("<ul>");
            foreach (var cart in cartDto.CartDetails)
            {
                message.AppendLine("<li>");
                message.AppendLine(cart.Product.Name + " x " + cart.Count);
                message.AppendLine("</li>");

            }
            Thread.Sleep(20000);
            message.AppendLine("</ul>");

            await LogAndEmail(message.ToString(), cartDto.CartHeader.Email!);
        }

        public async Task<bool> LogAndEmail(string message, string email)
        {
            try
            {
                EmailLogger logger = new EmailLogger()
                {
                    Email = email,
                    EmailSent = DateTime.Now,
                    Message = message,

                };

                await using var _db = new AppDbContext(_dbOptions);
                await _db.EmailLogger.AddAsync(logger);
                await _db.SaveChangesAsync();


                return true;
            }
            catch (Exception)
            {

                return false;
            }
        }

        public async Task RegisterUserEmailAndLog(string email)
        {
            string message = "User Registration Successfull. <br/> Email: " + email;

            await LogAndEmail(message.ToString(), "adminuser@admin.com");
        }
    }
}