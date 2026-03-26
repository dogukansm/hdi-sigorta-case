using System;
namespace HDI.Frameworks.Entity.Dto.Keyword
{
    public class UpdateKeywordDto
    {
        public Guid Id { get; set; }
        public string? Word { get; set; }
        public decimal? Weight { get; set; }
        public bool? Status { get; set; }
    }
}

