using System;

namespace HDI.Frameworks.Entity.Dto.Agreement
{
    public class CreateAgreementDto
    {
        public Guid TenantId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal RiskThreshold { get; set; }
    }
}
