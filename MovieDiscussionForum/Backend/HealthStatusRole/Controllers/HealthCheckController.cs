using HealthStatusRole.DTO;
using HealthStatusRole.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;
using System.Web.Mvc;
using RoutePrefixAttribute = System.Web.Http.RoutePrefixAttribute;

namespace HealthStatusRole.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    [RoutePrefix("api/health-status")]
    public class HealthStatusController : ApiController
    {
        private readonly HealthStatusRepository _repo = new HealthStatusRepository();

        // GET /api/health-status?hours=2&service=NotificationServiceRole
        [System.Web.Http.HttpGet, System.Web.Http.Route("")]
        public async Task<IHttpActionResult> Get([FromUri] int hours = 2, [FromUri] string service = null, [FromUri] int max = 100)
        {
            if (hours <= 0 || hours > 24) hours = 2;
            if (max <= 0 || max > 2000) max = 200; // safety

            var all = await _repo.GetLastHoursAsync(hours, service);

            // sortirano je već DESC u repozitorijumu; ako želiš, još jednom osiguraj:
            var ordered = all.OrderByDescending(x => x.CheckTime == default(DateTime) ? x.Timestamp.UtcDateTime : x.CheckTime);

            var paged = ordered.Take(max).Select(x => new HealthRowDto
            {
                ServiceName = x.ServiceName,
                CheckTimeUtc = x.CheckTime == default(DateTime) ? x.Timestamp.UtcDateTime : x.CheckTime,
                Status = x.Status
            }).ToList();

            // procenti nad SVIM slogovima u prozoru 
            var total = all.Count;
            var okCount = all.Count(i => string.Equals(i.Status, "OK", StringComparison.OrdinalIgnoreCase));
            var notOkCount = total - okCount;

            Console.WriteLine("Test");

            var response = new HealthStatusResponse
            {
                Items = paged,
                AvailabilityPercent = total == 0 ? 0 : Math.Round((okCount * 100.0) / total, 2),
                UnavailabilityPercent = total == 0 ? 0 : Math.Round((notOkCount * 100.0) / total, 2)
            };

            return Ok(response);
        }
    }
}