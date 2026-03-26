using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HDI.Frameworks.Core.Entity.Abstract;

namespace HDI.Frameworks.Core.Entity
{
	public class BaseEntity : IEntity
	{
		[Key]
		[Column("ID", Order = 0)]
		public Guid Id { get; set; } = Guid.NewGuid(); 

		[Column("STATUS", Order = 96)]
		public bool Status { get; set; } = true;

		[Column("CREATED_AT", Order = 97)]
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

		[Column("UPDATED_AT", Order = 98)]
		public DateTime? UpdatedAt { get; set; }

		[Column("IS_DELETED", Order = 99)]
		public bool IsDeleted { get; set; } = false;
	}
}

