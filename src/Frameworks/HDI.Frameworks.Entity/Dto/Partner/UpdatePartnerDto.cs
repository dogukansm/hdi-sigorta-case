using System;
namespace HDI.Frameworks.Entity.Dto.Partner
{
    public class UpdatePartnerDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? ContactEmail { get; set; }
        public bool? Status { get; set; }
    }
}

