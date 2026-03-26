using System;
using HDI.Frameworks.Core.Repository.Concrete;
using HDI.Frameworks.Entity.Model;
using HDI.Frameworks.Repository.Abstract;
using HDI.Frameworks.Repository.Context;

namespace HDI.Frameworks.Repository.Concrete
{
    public class FinancialStatementRepository : EntityRepositoryBase<FinancialStatement, DataContext>, IFinancialStatementRepository
    {
        public FinancialStatementRepository(DataContext context) : base(context) { }
    }
}

