using System;
using System.ComponentModel.DataAnnotations.Schema;
using HDI.Frameworks.Core.Entity;

namespace HDI.Frameworks.Entity.Model
{
	[Table("AGREEMENTS")]
	public class Agreement : BaseEntity
	{
		[Column("TENANT_ID", Order = 1)]
		public Guid TenantId { get; set; }

		[Column("NAME", Order = 2)]
		public string Name { get; set; }

		[Column("DESCRIPTION", Order = 3)]
		public string? Description { get; set; }

		[Column("START_DATE", Order = 4)]
		public DateTime StartDate { get; set; }

		[Column("END_DATE", Order = 5)]
		public DateTime EndDate { get; set; }

		[Column("RISK_THRESHOLD", Order = 6)]
		public decimal RiskThreshold { get; set; }

		public virtual ICollection<AgreementPartner> AgreementPartners { get; set; }
		public virtual ICollection<Keyword> Keywords { get; set; }
		public virtual ICollection<RiskAnalysis> RiskAnalyses { get; set; }
		public virtual ICollection<FinancialStatement> FinancialStatements { get; set; }
	}
}

