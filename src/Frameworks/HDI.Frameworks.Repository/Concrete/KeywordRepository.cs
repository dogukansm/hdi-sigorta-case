using System;
using HDI.Frameworks.Core.Repository.Concrete;
using HDI.Frameworks.Entity.Model;
using HDI.Frameworks.Repository.Abstract;
using HDI.Frameworks.Repository.Context;

namespace HDI.Frameworks.Repository.Concrete
{
    public class KeywordRepository : EntityRepositoryBase<Keyword, DataContext>, IKeywordRepository
    {
        public KeywordRepository(DataContext context) : base(context) { }
    }
}

