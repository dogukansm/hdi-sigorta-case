using System;
using System.ComponentModel.DataAnnotations.Schema;
using HDI.Frameworks.Core.Entity;

namespace HDI.Frameworks.Entity.Model
{
	[Table("PARTNERS")]
	public class Partner : BaseEntity
	{
        [Column("TENANT_ID", Order = 1)]
        public Guid TenantId { get; set; }

        [Column("NAME", Order = 2)]
		public string Name { get; set; }

		[Column("CODE", Order = 3)]
		public string Code { get; set; }

		[Column("API_KEY", Order = 4)]
		public string ApiKey { get; set; } = Guid.NewGuid().ToString();

		[Column("CONTACT_EMAIL", Order = 5)]
		public string? ContactEmail { get; set; }

		public virtual ICollection<AgreementPartner> AgreementPartners { get; set; }
		public virtual ICollection<BusinessTopic> BusinessTopics { get; set; }
	}
}

