using HealthMonitoringServiceRole.Repositories;
using Microsoft.WindowsAzure.ServiceRuntime;
using Microsoft.WindowsAzure.Storage.Queue;
using NotificationServiceRole.Contract;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;   // <= dodano
using System.Net.Sockets;
using System.ServiceModel;
using System.Threading.Tasks;

namespace HealthMonitoringServiceRole.HelperMethods
{
    public class HealthCheckHelper
    {
        private static readonly HttpClient httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(2)
        };

        // Mali rezultat da vratimo i OK i opis greške
        private sealed class PingResult
        {
            public bool Ok { get; set; }
            public string Error { get; set; }
        }

        public static async Task CheckMovieDiscussionServiceAsync(
            HealthCheckRepository checkRepo,
            AlertEmailRepository alertRepo,
            CloudQueue queue)
        {
            const string serviceName = "MovieDiscussionServiceRole";  // koristiće se u subject-u mejla
            bool isOk = false;
            string lastError = null;

            var candidates = new List<string>();

            // 1) Pokušaj preko RoleEnvironment da saznaš prave portove
            try
            {
                var role = RoleEnvironment.Roles[serviceName];
                foreach (var instance in role.Instances)
                {
                    if (!instance.InstanceEndpoints.ContainsKey("Endpoint1")) continue;

                    var ep = instance.InstanceEndpoints["Endpoint1"].IPEndpoint;
                    var p = ep.Port;

                    // pune adrese + lokalni aliasi na isti port
                    candidates.Add($"http://{ep}/api/HealthMonitoring");
                    candidates.Add($"http://{ep}/HealthMonitoring");
                    candidates.Add($"http://127.0.0.1:{p}/api/HealthMonitoring");
                    candidates.Add($"http://127.0.0.1:{p}/HealthMonitoring");
                    candidates.Add($"http://localhost:{p}/api/HealthMonitoring");
                    candidates.Add($"http://localhost:{p}/HealthMonitoring");
                }
            }
            catch (Exception ex)
            {
                Trace.TraceWarning($"[HEALTH] RoleEnvironment lookup failed: {ex.Message}");
            }

            // 2) Fallback (8080 iz .csdef) ako iznad nismo dobili ništa
            if (candidates.Count == 0)
            {
                candidates.Add("http://127.0.0.1:8080/api/HealthMonitoring");
                candidates.Add("http://localhost:8080/api/HealthMonitoring");
                candidates.Add("http://127.0.0.1:8080/HealthMonitoring");
                candidates.Add("http://localhost:8080/HealthMonitoring");
            }

            // 3) Pingaj jedinstvene kandidate redom
            foreach (var url in candidates.Distinct())
            {
                try
                {
                    var pr = await PingHttpServiceAsync(url);                 // CHANGED
                    if (pr.Ok)
                    {
                        Trace.TraceInformation($"[HEALTH] {serviceName} OK at {url}");
                        isOk = true;
                        lastError = null;
                        break; // dovoljno je da jedna instanca odgovori
                    }
                    else
                    {
                        lastError = pr.Error ?? "No response";
                        Trace.TraceWarning($"[HEALTH] {serviceName} NOT_OK at {url} | {lastError}");
                    }
                }
                catch (Exception ex)
                {
                    lastError = ex.Message;
                    Trace.TraceError($"[HEALTH] {serviceName} error pinging {url}: {ex.Message}");
                }
            }

            await checkRepo.SaveHealthCheckAsync(serviceName, isOk);

            if (!isOk)
            {
                // PROSLEDIMO NAZIV SERVISA + OPIS GREŠKE U QUEUE
                await QueueHelper.EnqueueAlertEmailsAsync(alertRepo, queue, serviceName, lastError);   // CHANGED
            }
        }

        public static async Task CheckNotificationServiceAsync(
            HealthCheckRepository checkRepo,
            AlertEmailRepository alertRepo,
            CloudQueue queue)
        {
            const string serviceName = "NotificationServiceRole";
            bool isOk = false;
            string lastError = null;

            try
            {
                var endpoint = NotificationHealthResolver.GetEndpoint();
                if (string.IsNullOrWhiteSpace(endpoint))
                {
                    lastError = "endpoint unavailable (not resolved)";
                    Trace.TraceWarning($"[HEALTH] {serviceName} endpoint unavailable (not resolved).");
                }
                else
                {
                    var pr = await PingTcpEndpointAsync(endpoint, 1500); // čisti TCP ping (bez poziva HealthCheck)
                    isOk = pr.Ok;
                    lastError = pr.Error;
                    Trace.TraceInformation($"[HEALTH] {serviceName} {(isOk ? "OK" : "NOT_OK")} at {endpoint}{(string.IsNullOrEmpty(lastError) ? "" : " | " + lastError)}");
                }
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
                Trace.TraceError($"[HEALTH] Error while checking {serviceName}: {ex.Message}");
                isOk = false;
            }

            await checkRepo.SaveHealthCheckAsync(serviceName, isOk);

            if (!isOk)
                await QueueHelper.EnqueueAlertEmailsAsync(alertRepo, queue, serviceName, lastError);
            else
                await alertRepo.ResetAllEmailStatusesAsync(); // da sledeći pad ponovo pošalje mejlove
        }

        // === TCP liveness za net.tcp endpoint ===
        private static async Task<PingResult> PingTcpEndpointAsync(string netTcpAddress, int timeoutMs = 1500)
        {
            try
            {
                var uri = new Uri(netTcpAddress);             // npr. net.tcp://host:port/xyz
                var host = uri.Host;
                var port = uri.Port > 0 ? uri.Port : 808;     // default ako nije naveden

                using (var tcp = new TcpClient())
                {
                    var connectTask = tcp.ConnectAsync(host, port);
                    var completed = await Task.WhenAny(connectTask, Task.Delay(timeoutMs)) == connectTask;

                    if (!completed) return new PingResult { Ok = false, Error = "tcp timeout" };
                    if (!tcp.Connected) return new PingResult { Ok = false, Error = "tcp not connected" };

                    return new PingResult { Ok = true };
                }
            }
            catch (Exception ex)
            {
                return new PingResult { Ok = false, Error = ex.Message };
            }
        }


        // === HTTP health ping (vratimo i error poruku)
        private static async Task<PingResult> PingHttpServiceAsync(string url)
        {
            try
            {
                Trace.TraceInformation($"[HTTP Ping] GET {url}");
                var response = await httpClient.GetAsync(url);
                var body = await response.Content.ReadAsStringAsync();

                var normalized = (body ?? string.Empty).Trim().Trim('"');
                var ok = response.IsSuccessStatusCode && normalized == "I am alive";

                var err = ok ? null : $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}; body='{normalized}'";
                Trace.TraceInformation($"[HTTP Ping] {url} -> {(int)response.StatusCode} {response.ReasonPhrase}; body='{normalized}' (ok={ok})");

                return new PingResult { Ok = ok, Error = err };
            }
            catch (Exception ex)
            {
                Trace.TraceError($"[HTTP Ping] Error contacting {url}: {ex.Message}");
                return new PingResult { Ok = false, Error = ex.Message };
            }
        }
    }
}