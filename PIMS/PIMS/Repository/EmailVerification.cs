using System.Net;
using System.Net.Mail;

namespace PIMS.Repository
{
    public class EmailVerification
    {
        string VerificationCode;
        
       public  EmailVerification()
        {

        }

        //public string Random()
        //{
        //    string random;




        //    return random;
        //}
        //public Task SendEmailAsync(string email, string subject, string htmlMessage)
        //{
        //    var client = new SmtpClient(_smtp.Host, _smtp.Port)
        //    {
        //        Credentials = new NetworkCredential(_smtp.Username, _smtp.Password),
        //        EnableSsl = _smtp.EnableSsl,
        //    };

        //    var mailMessage = new MailMessage
        //    {
        //        From = new MailAddress(_smtp.FromEmail),
        //        Subject = subject,
        //        Body = htmlMessage,
        //        IsBodyHtml = true,
        //    };
        //    mailMessage.To.Add(email);

        //    return client.SendMailAsync(mailMessage);
        //}
        public  Boolean verification(string code)
        {
            if(string.Equals(code,VerificationCode))
            {
                return true;
            }
            else
            {
                return false;
            }
           
        }
    }
}
