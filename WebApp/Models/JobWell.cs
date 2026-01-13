using System;
using System.Collections.Generic;

namespace WebApp.Models
{
    public class JobWell
    {
        public Guid JobWellId { get; set; }
        public string? EDMCompanyId { get; set; }
        public string? EDMProjectId { get; set; }
        public string? EDMSiteId { get; set; }
        public string? EDMWellId { get; set; }
        public string? WellName { get; set; }
    }

    
}
