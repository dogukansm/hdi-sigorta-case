using System;
using System.ComponentModel.DataAnnotations.Schema;
using HDI.Frameworks.Core.Entity;

namespace HDI.Frameworks.Entity.Model
{
	[Table("AGREEMENT_PARTNERS")]
	public class AgreementPartner : BaseEntity
	{
		[Column("AGREEMENT_ID", Order = 1)]
		public Guid AgreementId { get; set; }

		[Column("PARTNER_ID", Order = 2)]
		public Guid PartnerId { get; set; }

		public virtual Agreement Agreement { get; set; }
		public virtual Partner Partner { get; set; }
	}
}

