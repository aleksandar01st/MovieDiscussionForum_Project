using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;
using System.Web.Http.Filters;

namespace MovieDiscussionServiceRole
{
    public static class WebApiConfig
    {
		public static void Register(HttpConfiguration config)
		{
			// CORS (kao kolega)
			var cors = new EnableCorsAttribute("*", "*", "*");
			config.EnableCors(cors);

			// Bitno: veži [Authorize] na OWIN Bearer
			config.SuppressDefaultHostAuthentication();
			config.Filters.Add(new HostAuthenticationFilter("Bearer"));

			config.MapHttpAttributeRoutes();

			config.Routes.MapHttpRoute(
				name: "DefaultApi",
				routeTemplate: "api/{controller}/{id}",
				defaults: new { id = RouteParameter.Optional }
			);
		}
	}
}
