using System;
using HDI.Frameworks.Core.Repository.Concrete;
using HDI.Frameworks.Entity.Model;
using HDI.Frameworks.Repository.Abstract;
using HDI.Frameworks.Repository.Context;

namespace HDI.Frameworks.Repository.Concrete
{
    public class PartnerRepository : EntityRepositoryBase<Partner, DataContext>, IPartnerRepository
    {
        public PartnerRepository(DataContext context) : base(context) { }
    }
}

