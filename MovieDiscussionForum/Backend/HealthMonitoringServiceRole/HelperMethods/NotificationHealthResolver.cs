using Microsoft.WindowsAzure.ServiceRuntime;

public static class NotificationHealthResolver
{
	private static readonly object _lock = new object();
	private static string _cached;

	public static string GetEndpoint()
	{
		// (opciono) override iz .cscfg, ali samo ako si dodala setting u .csdef/.cscfg
		// var fromCfg = CloudConfigurationManager.GetSetting("NotificationHealthEndpoint");
		// if (!string.IsNullOrWhiteSpace(fromCfg)) return fromCfg;

		if (!string.IsNullOrEmpty(_cached)) return _cached;

		lock (_lock)
		{
			if (!string.IsNullOrEmpty(_cached)) return _cached;

			try
			{
				if (RoleEnvironment.IsAvailable && RoleEnvironment.Roles.ContainsKey("NotificationServiceRole"))
				{
					foreach (var inst in RoleEnvironment.Roles["NotificationServiceRole"].Instances)
					{
						if (inst.InstanceEndpoints.ContainsKey("HealthMonitoring"))
						{
							var ep = inst.InstanceEndpoints["HealthMonitoring"].IPEndpoint;
							_cached = $"net.tcp://{ep}/HealthMonitoring"; // <— ISTI PATH
							return _cached;
						}
					}
				}
			}
			catch { /* ignore */ }

			return null;
		}
	}

	public static void Invalidate()
	{
		lock (_lock) { _cached = null; }
	}
}
