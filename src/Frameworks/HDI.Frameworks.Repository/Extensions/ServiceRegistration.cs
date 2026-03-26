using System;
using HDI.Frameworks.Repository.Abstract;
using HDI.Frameworks.Repository.Concrete;
using HDI.Frameworks.Repository.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HDI.Frameworks.Repository.Extensions
{
	public static class ServiceRegistration
	{
        public static IServiceCollection AddRepositoryConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<DataContext>(opt =>
                opt.UseSqlServer(configuration.GetConnectionString("Default")));

            services.AddScoped<IAgreementRepository, AgreementRepository>();
            services.AddScoped<IPartnerRepository, PartnerRepository>();
            services.AddScoped<IAgreementPartnerRepository, AgreementPartnerRepository>();
            services.AddScoped<IKeywordRepository, KeywordRepository>();
            services.AddScoped<IBusinessTopicRepository, BusinessTopicRepository>();
            services.AddScoped<IKeywordMatchRepository, KeywordMatchRepository>();
            services.AddScoped<IRiskAnalysisRepository, RiskAnalysisRepository>();
            services.AddScoped<IFinancialStatementRepository, FinancialStatementRepository>();
            services.AddScoped<IForecastRepository, ForecastRepository>();
            services.AddScoped<IForecastAuditRepository, ForecastAuditRepository>();
            services.AddScoped<ITenantRepository, TenantRepository>();

            return services;
        }
    }
}

