using System;
namespace HDI.Frameworks.Entity.Dto.FinancialStatement
{
    public class UpdateFinancialStatementDto
    {
        public Guid Id { get; set; }
        public DateTime? PeriodStart { get; set; }
        public DateTime? PeriodEnd { get; set; }
        public decimal? TotalRisk { get; set; }
        public decimal? TotalRevenue { get; set; }
        public decimal? NetProfit { get; set; }
        public bool? Status { get; set; }
    }
}

