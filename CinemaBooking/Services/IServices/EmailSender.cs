using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore.Migrations.Internal;
using System.Net;
using System.Net.Mail;

namespace CinemaBooking.Services;

public class EmailSender : IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var client = new SmtpClient("smtp.gmail.com", 587)
        {
            EnableSsl = true,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential("am9281893@gmail.com", "djde cdfb hpnr zgku")
        };
        return client.SendMailAsync(
                   new MailMessage(from: "am9281893@gmail.com",
                   to: email,
                   subject,
                   htmlMessage
                   )
                   {
                       IsBodyHtml = true
                   });
    }
}
