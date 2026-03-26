using System;
namespace HDI.Frameworks.Core.Entity.Abstract
{
	public interface IEntity
	{
		Guid Id { get; set; }
		bool IsDeleted { get; set; }
		DateTime? UpdatedAt { get; set; }
	}
}

