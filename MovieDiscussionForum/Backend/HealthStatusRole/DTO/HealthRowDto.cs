using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HealthStatusRole.DTO
{
    public class HealthRowDto
    {
        public string ServiceName { get; set; }
        public DateTime CheckTimeUtc { get; set; }
        public string Status { get; set; }
    }
}