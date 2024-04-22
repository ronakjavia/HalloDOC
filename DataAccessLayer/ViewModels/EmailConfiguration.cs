using System.Net;
using System.Net.Mail;

namespace DataAccessLayer.ViewModels
{
    public class EmailConfiguration
    {
        public string From { get; set; }
        public string SmtpServer { get; set; }
        public int Port { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }

        public int TimeOut { get; set; }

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

            using (var smtpClient = new SmtpClient(SmtpServer))
            {
                smtpClient.Port = Port;
                smtpClient.Credentials = new NetworkCredential(UserName, Password);
                smtpClient.EnableSsl = true;
                smtpClient.Timeout = 100000;
                smtpClient.Send(message);
            }
            return true;
        }
        
        public async Task<Boolean> SendDocMailP(String To, String Subject, String Body, string[] FileName)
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

            foreach(string fileName in FileName)
            {
                var filePath = "wwwroot/Files/PhyFiles/" + fileName;

                if(File.Exists(filePath))
                {
                    var attachment = new Attachment(filePath);
                    message.Attachments.Add(attachment);
                }
            }

            using (var smtpClient = new SmtpClient(SmtpServer))
            {
                smtpClient.Port = Port;
                smtpClient.Credentials = new NetworkCredential(UserName, Password);
                smtpClient.EnableSsl = true;

                smtpClient.Send(message);
            }
            return true;
        }
        
        public async Task<Boolean> SendDocMail(String To, String Subject, String Body, string[] FileName)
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

            foreach(string fileName in FileName)
            {
                var filePath = "wwwroot/Files/UploadFiles/" + fileName;

                if(File.Exists(filePath))
                {
                    var attachment = new Attachment(filePath);
                    message.Attachments.Add(attachment);
                }
            }

            using (var smtpClient = new SmtpClient(SmtpServer))
            {
                smtpClient.Port = Port;
                smtpClient.Credentials = new NetworkCredential(UserName, Password);
                smtpClient.EnableSsl = true;

                smtpClient.Send(message);
            }
            return true;
        }
    }
}
