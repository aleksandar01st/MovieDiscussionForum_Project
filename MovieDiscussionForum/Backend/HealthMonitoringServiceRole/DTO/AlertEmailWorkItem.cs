using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthMonitoringServiceRole.DTO
{
    public sealed class AlertEmailWorkItem
    {
        public string To { get; set; }
        public string ServiceName { get; set; }
        public System.DateTime WhenUtc { get; set; }
        public string Error { get; set; }
    }

}
