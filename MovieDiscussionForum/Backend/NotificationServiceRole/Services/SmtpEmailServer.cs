using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationServiceRole.Services
{
	using System.Collections.Generic;
	using System.Linq;
	using System.Net;
	using System.Net.Mail;
	using System.Threading.Tasks;

	namespace NotificationServiceRole.Services
	{
		public class SmtpEmailSender : IEmailSender
		{
			private readonly string _host; private readonly int _port; private readonly bool _ssl;
			private readonly string _user; private readonly string _pass; private readonly string _from;

			public SmtpEmailSender(string host, int port, bool ssl, string user, string pass, string from)
			{ _host = host; _port = port; _ssl = ssl; _user = user; _pass = pass; _from = from; }

			public async Task SendAsync(IEnumerable<string> recipients, string subject, string body)
			{
				using (var c = new SmtpClient(_host, _port) { EnableSsl = _ssl, Credentials = new NetworkCredential(_user, _pass) })
				using (var m = new MailMessage { From = new MailAddress(_from), Subject = subject, Body = body, IsBodyHtml = false })
				{
					foreach (var r in recipients.Distinct()) m.To.Add(r);
					await c.SendMailAsync(m);
				}
			}
		}
	}

}
