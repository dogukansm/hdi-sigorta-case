using System;
using System.ComponentModel.DataAnnotations.Schema;
using HDI.Frameworks.Core.Entity;

namespace HDI.Frameworks.Entity.Model
{
	[Table("TENANTS")]
	public class Tenant : BaseEntity
	{
		[Column("NAME", Order = 1)]
		public string Name { get; set; }

		[Column("CODE", Order = 2)]
		public string Code { get; set; }

		[Column("DOMAIN", Order = 3)]
		public string? Domain { get; set; }

		[Column("DESCRIPTION", Order = 4)]
		public string? Description { get; set; }

		public virtual ICollection<AppUser> AppUsers { get; set; }
		public virtual ICollection<AppRole> AppRoles { get; set; }
	}
}

