using System;
using HDI.Frameworks.Entity.Enum;

namespace HDI.Frameworks.Entity.Dto.Forecast
{
    public class UpdateForecastDto
    {
        public Guid Id { get; set; }
        public DateTime? ForecastDate { get; set; }
        public decimal? PredictedRisk { get; set; }
        public decimal? PredictedRevenue { get; set; }
        public ForecastStatus? ForecastStatus { get; set; }
        public bool? Status { get; set; }
    }
}

