using System;
using System.ComponentModel.DataAnnotations.Schema;
using HDI.Frameworks.Core.Entity;

namespace HDI.Frameworks.Entity.Model
{
	[Table("KEYWORDS")]
	public class Keyword : BaseEntity
	{
		[Column("WORD", Order = 1)]
		public string Word { get; set; }

		[Column("WEIGHT", Order = 2)]
		public decimal Weight { get; set; } = 1.0m;

		[Column("AGREEMENT_ID", Order = 3)]
		public Guid AgreementId { get; set; }

		public virtual Agreement Agreement { get; set; }
		public virtual ICollection<KeywordMatch> KeywordMatches { get; set; }
	}
}

