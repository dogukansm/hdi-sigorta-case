using System;
namespace HDI.Frameworks.Entity.Dto.Tenant
{
    public class UpdateTenantDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Domain { get; set; }
        public string? Description { get; set; }
        public bool? Status { get; set; }
    }
}

