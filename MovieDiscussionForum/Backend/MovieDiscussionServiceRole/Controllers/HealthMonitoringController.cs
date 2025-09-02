using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace MovieDiscussionServiceRole.Controllers
{
	[AllowAnonymous]
	[RoutePrefix("api")]
	public class HealthMonitoringController : ApiController
	{
		[HttpGet]
		[Route("HealthMonitoring")]
		public IHttpActionResult Get() => Ok("I am alive");
	}

}