using System;
using System.ComponentModel.DataAnnotations.Schema;
using HDI.Frameworks.Core.Entity;

namespace HDI.Frameworks.Entity.Model
{
	[Table("FORECAST_AUDIT")]
	public class ForecastAudit : BaseEntity
	{
		[Column("FORECAST_ID", Order = 1)]
		public Guid ForecastId { get; set; }

		[Column("ACTUAL_RISK", Order = 2)]
		public decimal ActualRisk { get; set; }

		[Column("ACTUAL_REVENUE", Order = 3)]
		public decimal ActualRevenue { get; set; }

		[Column("DEVIATION_PERCENT", Order = 4)]
		public decimal DeviationPercent { get; set; }

		[Column("AUDIT_NOTES", Order = 5)]
		public string? AuditNotes { get; set; }

		public virtual Forecast Forecast { get; set; }

	}
}

