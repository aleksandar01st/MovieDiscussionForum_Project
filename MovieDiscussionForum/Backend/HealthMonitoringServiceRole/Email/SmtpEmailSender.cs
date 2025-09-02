using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace HealthMonitoringServiceRole.Email
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly string host;
        private readonly int port;
        private readonly bool ssl;
        private readonly string user;
        private readonly string pass;
        private readonly string from;

        public SmtpEmailSender(string host, int port, bool ssl, string user, string pass, string from)
        {
            this.host = host; this.port = port; this.ssl = ssl;
            this.user = user; this.pass = pass; this.from = from;
        }

        public async Task SendAsync(IEnumerable<string> to, string subject, string body)
        {
            using (var client = new SmtpClient(host, port) { EnableSsl = ssl })
            {
                if (!string.IsNullOrWhiteSpace(user))
                    client.Credentials = new NetworkCredential(user, pass);

                using (var mail = new MailMessage())
                {
                    mail.From = new MailAddress(from);
                    foreach (var addr in to.Select(a => a.Trim()).Where(a => a.Length > 0).Distinct())
                        mail.To.Add(addr);

                    mail.Subject = subject;
                    mail.Body = body;
                    mail.IsBodyHtml = false;

                    await client.SendMailAsync(mail);
                }
            }
        }
    }

}
