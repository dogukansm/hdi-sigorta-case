using System;
using System.ComponentModel.DataAnnotations.Schema;
using HDI.Frameworks.Core.Entity;

namespace HDI.Frameworks.Entity.Model
{
	[Table("BUSINESS_TOPICS")]
	public class BusinessTopic : BaseEntity
	{
        [Column("TENANT_ID", Order = 1)]
        public Guid TenantId { get; set; }

        [Column("TITLE", Order = 2)]
		public string Title { get; set; }

		[Column("CONTENT", Order = 3)]
		public string Content { get; set; }

		[Column("PARTNER_ID", Order = 4)]
		public Guid PartnerId { get; set; }

		[Column("AGREEMENT_ID", Order = 5)]
		public Guid AgreementId { get; set; }

		[Column("CALCULATED_RISK", Order = 6)]
		public decimal? CalculatedRisk { get; set; }

		[Column("IS_PROCESSED", Order = 7)]
		public bool IsProcessed { get; set; } = false;

		public virtual Partner Partner { get; set; }
		public virtual Agreement Agreement { get; set; }
		public virtual ICollection<KeywordMatch> KeywordMatches { get; set; }
		public virtual RiskAnalysis RiskAnalysis { get; set; }
	}
}

