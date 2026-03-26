using System;
using HDI.Frameworks.Core.Repository.Concrete;
using HDI.Frameworks.Entity.Model;
using HDI.Frameworks.Repository.Abstract;
using HDI.Frameworks.Repository.Context;

namespace HDI.Frameworks.Repository.Concrete
{
    public class KeywordMatchRepository : EntityRepositoryBase<KeywordMatch, DataContext>, IKeywordMatchRepository
    {
        public KeywordMatchRepository(DataContext context) : base(context) { }
    }
}

