using System;
using System.ComponentModel.DataAnnotations.Schema;
using HDI.Frameworks.Core.Entity;

namespace HDI.Frameworks.Entity.Model
{
	[Table("FINANCIAL_STATEMENT")]
	public class FinancialStatement : BaseEntity
	{
        [Column("TENANT_ID", Order = 1)]
        public Guid TenantId { get; set; }

        [Column("AGREEMENT_ID", Order = 2)]
		public Guid AgreementId { get; set; }

		[Column("PERIOD_START", Order = 3)]
		public DateTime PeriodStart { get; set; }

		[Column("PERIOD_END", Order = 4)]
		public DateTime PeriodEnd { get; set; }

		[Column("TOTAL_RISK", Order = 5)]
		public decimal TotalRisk { get; set; }

		[Column("TOTAL_REVENUE", Order = 6)]
		public decimal TotalRevenue { get; set; }

		[Column("NET_PROFIT", Order = 7)]
		public decimal NetProfit { get; set; }

		public virtual Agreement Agreement { get; set; }
		public virtual ICollection<Forecast> Forecasts { get; set; }
	}
}

