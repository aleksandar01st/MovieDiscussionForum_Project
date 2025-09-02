using Microsoft.WindowsAzure.ServiceRuntime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthMonitoringServiceRole.HelperMethods
{
    public class NotificationEndpointFinder
    {
        public static string GetHealthMonitoringEndpoint()
        {
            var role = RoleEnvironment.Roles["NotificationServiceRole"];
            var instance = role.Instances.First(); 
            var endpoint = instance.InstanceEndpoints["HealthMonitoring"];

            return $"net.tcp://{endpoint.IPEndpoint}/HealthMonitoring";
        }
    }
}
