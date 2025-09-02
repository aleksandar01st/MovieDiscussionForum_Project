using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthMonitoringServiceRole.Email
{
    internal interface IEmailSender
    {
        Task SendAsync(IEnumerable<string> to, string subject, string body);
    }
}
