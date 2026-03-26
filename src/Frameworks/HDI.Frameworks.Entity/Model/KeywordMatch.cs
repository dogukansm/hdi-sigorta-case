using System;
using System.ComponentModel.DataAnnotations.Schema;
using HDI.Frameworks.Core.Entity;

namespace HDI.Frameworks.Entity.Model
{
	[Table("KEYWORD_MATCHES")]
	public class KeywordMatch : BaseEntity
	{
		[Column("BUSINESS_TOPIC_ID", Order = 1)]
		public Guid BusinessTopicId { get; set; }

		[Column("KEYWORD_ID", Order = 2)]
		public Guid KeywordId { get; set; }

		[Column("OCCURRENCE_COUNT", Order = 3)]
		public int OccurrenceCount { get; set; }

		public virtual BusinessTopic BusinessTopic { get; set; }
		public virtual Keyword Keyword { get; set; }
	}
}

