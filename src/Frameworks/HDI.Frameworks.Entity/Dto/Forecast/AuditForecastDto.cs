using System;
namespace HDI.Frameworks.Entity.Dto.Forecast
{
    public class AuditForecastDto
    {
        public Guid ForecastId { get; set; }
        public decimal ActualRisk { get; set; }
        public decimal ActualRevenue { get; set; }
        public string? AuditNotes { get; set; }
    }
}

