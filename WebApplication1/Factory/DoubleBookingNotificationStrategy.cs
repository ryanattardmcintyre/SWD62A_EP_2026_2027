using Common.Interfaces;
using System.Net;

namespace WebApplication1.Factory
{
    public class DoubleBookingNotificationStrategy :
        INotificationStrategy
    {
        public void Notify(string applicantEmail, string adminEmail, string message)
        {
            System.IO.File.AppendAllLines("bookings.log",
                 new List<string>() { message });

            /*using (var sw = System.IO.File.AppendText("bookings.log"))
            {
                sw.WriteLine(message);
            }*/


          /*  System.Net.Mail.MailMessage mm = new System.Net.Mail.MailMessage("noreply@ourlibrary.com", applicantEmail);
            mm.CC.Add(adminEmail);
            
            mm.Subject = "Failed Booking";
            mm.Body = "Dear member, <br/>Failed booking because book is already reserved.  Detailed message: <br/>"
                       + message;
            mm.IsBodyHtml = true;

            System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient("smtp.gmail.com", 586 );
            client.Credentials = new NetworkCredential("username", "password");
            client.Send(mm);*/
        }
    }
}
