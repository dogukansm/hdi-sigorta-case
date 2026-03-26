using System;
using System.ComponentModel.DataAnnotations.Schema;
using HDI.Frameworks.Core.Entity;
using HDI.Frameworks.Entity.Enum;

namespace HDI.Frameworks.Entity.Model
{
	[Table("FORECAST")]
	public class Forecast : BaseEntity
	{
		[Column("FINANCIAL_STATEMENT_ID", Order = 1)]
		public Guid FinancialStatementId { get; set; }

		[Column("FORECAST_DATE", Order = 2)]
		public DateTime ForecastDate { get; set; }

		[Column("PREDICTED_RISK", Order = 3)]
		public decimal PredictedRisk { get; set; }

		[Column("PREDICTED_REVENUE", Order = 4)]
		public decimal PredictedRevenue { get; set; }

		[Column("FORECAST_STATUS", Order = 5)]
		public ForecastStatus ForecastStatus { get; set; } = ForecastStatus.Pending;

		public virtual FinancialStatement FinancialStatement { get; set; }
		public virtual ForecastAudit ForecastAudit { get; set; }
	}
}

