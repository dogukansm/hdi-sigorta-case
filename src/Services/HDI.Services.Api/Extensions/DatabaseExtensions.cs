using System;
using HDI.Frameworks.Repository.Context;
using Microsoft.EntityFrameworkCore;

namespace HDI.Services.Api.Extensions
{
	public static class DatabaseExtensions
	{
		public static IServiceCollection AddDatabaseConfiguration(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddDbContext<DataContext>(options => options.UseSqlServer(configuration.GetConnectionString("Default")));

			return services;
		}
	}
}

