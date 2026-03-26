using System;
using HDI.Frameworks.Entity.Model;
using HDI.Frameworks.Repository.Context;
using Microsoft.AspNetCore.Identity;

namespace HDI.Services.Api.Extensions
{
	public static class IdentityExtensions
	{
		public static IServiceCollection AddIdentityConfiguration(this IServiceCollection services)
		{
			services.AddIdentity<AppUser, AppRole>(options =>
			{
				options.User.RequireUniqueEmail = true;
				options.Password.RequireDigit = false;
				options.Password.RequireUppercase = false;
				options.Password.RequireNonAlphanumeric = false;
				options.Password.RequiredLength = 6;
			}).AddEntityFrameworkStores<DataContext>().AddDefaultTokenProviders();

			return services;
		}
	}
}

