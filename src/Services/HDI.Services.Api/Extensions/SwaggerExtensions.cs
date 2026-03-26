using System;
using Microsoft.OpenApi.Models;

namespace HDI.Services.Api.Extensions
{
	public static class SwaggerExtensions
	{
        public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "HDI API",
                    Version = "v1"
                });

                // Controller bazlı gruplama
                c.TagActionsBy(api => new[] { api.GroupName ?? api.ActionDescriptor.RouteValues["controller"] });
                c.DocInclusionPredicate((_, __) => true);

                // JWT Bearer tanımı
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Token'ı girin. Örnek: eyJhbGci..."
                });

                // Tüm endpoint'lere JWT zorunluluğu
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });

                // Auth controller'ı en üste al
                c.OrderActionsBy(api =>
                    api.ActionDescriptor.RouteValues["controller"] == "Auth" ? "0" :
                    api.ActionDescriptor.RouteValues["controller"]);
            });

            return services;
        }
    }
}

