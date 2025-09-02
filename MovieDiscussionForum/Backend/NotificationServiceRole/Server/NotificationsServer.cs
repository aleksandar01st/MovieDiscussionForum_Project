using Microsoft.WindowsAzure.ServiceRuntime;
using NotificationServiceRole.Contract;
using NotificationServiceRole.Services;
using System;
using System.Diagnostics;
using System.ServiceModel;

namespace NotificationServiceRole.Server
{
	public class NotificationsServer
	{
		private ServiceHost host;
		private const string EndpointName = "HealthMonitoring";
		private const string Path = "HealthMonitoring"; // <— PATH NA KOJEM SLUŠAMO

		public void Open()
		{
			try
			{
				var ep = RoleEnvironment.CurrentRoleInstance.InstanceEndpoints[EndpointName].IPEndpoint;
				var address = $"net.tcp://{ep}/{Path}";

				var binding = new NetTcpBinding(SecurityMode.None);
				binding.Security.Transport.ClientCredentialType = TcpClientCredentialType.None;

				// (nije obavezno, ali pomaže kod timeout-ova)
				binding.OpenTimeout = TimeSpan.FromSeconds(10);
				binding.SendTimeout = TimeSpan.FromSeconds(10);
				binding.ReceiveTimeout = TimeSpan.FromSeconds(10);
				binding.CloseTimeout = TimeSpan.FromSeconds(5);

				host = new ServiceHost(typeof(HealthMonitoringService));
				host.AddServiceEndpoint(typeof(IHealthMonitoring), binding, address);

				host.Open();
				Trace.TraceInformation($"[NOTIF] Health endpoint listening at {address}");
			}
			catch (Exception e)
			{
				Trace.TraceError($"[NOTIF] Host open error: {e.Message}");
				host?.Abort();
			}
		}

		public void Close()
		{
			try { host?.Close(); }
			catch { host?.Abort(); }
		}
	}
}
