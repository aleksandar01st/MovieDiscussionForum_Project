using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationServiceRole.Services
{
	public interface IEmailSender
	{
		Task SendAsync(IEnumerable<string> recipients, string subject, string body);
	}
}
