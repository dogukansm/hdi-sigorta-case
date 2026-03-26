using System;
using HDI.Frameworks.Business.Abstract;
using HDI.Frameworks.Business.Concrete;
using Microsoft.Extensions.DependencyInjection;

namespace HDI.Frameworks.Business.Extensions
{
	public static class ServiceRegistration
	{
        public static IServiceCollection AddBusinessConfiguration(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthManagement>();
            services.AddScoped<IAgreementService, AgreementManagement>();
            services.AddScoped<IPartnerService, PartnerManagement>();
            services.AddScoped<IAgreementPartnerService, AgreementPartnerManagement>();
            services.AddScoped<IKeywordService, KeywordManagement>();
            services.AddScoped<IBusinessTopicService, BusinessTopicManagement>();
            services.AddScoped<IRiskAnalysisService, RiskAnalysisManagement>();
            services.AddScoped<IFinancialStatementService, FinancialStatementManagement>();
            services.AddScoped<IForecastService, ForecastManagement>();
            services.AddScoped<IForecastAuditService, ForecastAuditManagement>();
            services.AddScoped<ITenantService, TenantManagement>();

            return services;
        }
    }
}

