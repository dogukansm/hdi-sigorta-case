using System;

namespace HDI.Frameworks.Entity.Dto.Partner
{
    public class CreatePartnerDto
    {
        public Guid TenantId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string? ContactEmail { get; set; }
    }
}
