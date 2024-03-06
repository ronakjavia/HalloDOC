using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.ViewModels
{
    public class EmailConfiguration
    {
        public string From { get; set; }
        public string SmtpServer { get; set; }
        public int Port { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }

        #region SendMail
        public Boolean SendMail(String To, String Subject, String Body)
        {
            ServicePointManager.ServerCertificateValidationCallback =
                (sender, certificate, chain, sslPolicyErrors) => true;

            //send mail
            MailMessage message = new MailMessage();
            message.From = new MailAddress(From);
            message.Subject = Subject;
            message.To.Add(new MailAddress(To));
            message.Body = Body;
            message.IsBodyHtml = true;

            //if ("C:\\Users\\pca176\\Documents\\AdminHalloDoc\\AdminHalloDoc\\wwwroot\\Upload\\60\\htmltable (41)-20240228061436.xls" != null)
            //{
            //    message.Attachments.Add(new Attachment("C:\\Users\\pca176\\Documents\\AdminHalloDoc\\AdminHalloDoc\\wwwroot\\Upload\\60\\htmltable (41)-20240228061436.xls"));
            //}
            //if (Attachments != null)
            //{
            //    foreach (IFormFile attachment in Attachments)
            //    {
            //        string fileName = Path.GetFileName(attachment.FileName);
            //        message.Attachments.Add(new Attachment(attachment.OpenReadStream(), fileName));
            //    }
            //}

            using (var smtpClient = new SmtpClient(SmtpServer))
            {
                smtpClient.Port = Port;
                smtpClient.Credentials = new NetworkCredential(UserName, Password);
                smtpClient.EnableSsl = true;

                smtpClient.Send(message);
            }
            return true;
        }
        #endregion
    }
}
