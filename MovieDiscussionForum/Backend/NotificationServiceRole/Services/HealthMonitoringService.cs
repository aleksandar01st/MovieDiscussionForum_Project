using NotificationServiceRole.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationServiceRole.Services
{
    public class HealthMonitoringService : IHealthMonitoring
    {
        public string HealthCheck() => "I am alive";
    }
}
