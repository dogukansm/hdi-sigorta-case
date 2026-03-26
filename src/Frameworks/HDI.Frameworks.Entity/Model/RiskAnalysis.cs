using System;
using System.ComponentModel.DataAnnotations.Schema;
using HDI.Frameworks.Core.Entity;
using HDI.Frameworks.Entity.Enum;

namespace HDI.Frameworks.Entity.Model
{
	[Table("RISK_ANALYSES")]
	public class RiskAnalysis : BaseEntity
	{
		[Column("BUSINESS_TOPIC_ID", Order = 1)]
		public Guid BusinessTopicId { get; set; }

		[Column("AGREEMENT_ID", Order = 2)]
		public Guid AgreementId { get; set; }

		[Column("RISK_SCORE", Order = 3)]
		public decimal RiskScore { get; set; }

		[Column("RISK_LEVEL", Order = 4)]
		public RiskLevel RiskLevel { get; set; }

		[Column("NOTES", Order = 5)]
		public string? Notes { get; set; }

		public virtual BusinessTopic BusinessTopic { get; set; }
		public virtual Agreement Agreement { get; set; }
	}
}

