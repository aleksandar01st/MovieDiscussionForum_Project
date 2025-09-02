using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HealthStatusRole.DTO
{
    public class HealthStatusResponse
    {
        public List<HealthRowDto> Items { get; set; } = new List<HealthRowDto>();

        // zbirni podaci
        public double AvailabilityPercent { get; set; }
        public double UnavailabilityPercent { get; set; }
    }
}