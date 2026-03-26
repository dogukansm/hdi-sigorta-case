using System;
using HDI.Frameworks.Entity.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HDI.Frameworks.Repository.Context
{
	public class DataContext : IdentityDbContext<AppUser, AppRole, Guid>
	{
		public DataContext(DbContextOptions<DataContext> options) : base(options)
		{

		}

		public DbSet<Tenant> Tenants { get; set; }
		public DbSet<RefreshToken> RefreshTokens { get; set; }

		public DbSet<Agreement> Agreements { get; set; }
		public DbSet<Partner> Partners { get; set; }
		public DbSet<AgreementPartner> AgreementPartners { get; set; }
		public DbSet<Keyword> Keywords { get; set; }
		public DbSet<BusinessTopic> BusinessTopics { get; set; }
		public DbSet<KeywordMatch> KeywordMatches { get; set; }
		public DbSet<RiskAnalysis> RiskAnalyses { get; set; }
		public DbSet<FinancialStatement> FinancialStatements { get; set; }
		public DbSet<Forecast> Forecasts { get; set; }
		public DbSet<ForecastAudit> ForecastAudits { get; set; }

		protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

			builder.Entity<AppUser>(entity =>
			{
				entity.ToTable("APP_USERS");

				entity.Property(x => x.Id).HasColumnName("ID").HasColumnOrder(1);
				entity.Property(x => x.UserName).HasColumnName("USERNAME").HasColumnOrder(2);
				entity.Property(x => x.NormalizedUserName).HasColumnName("NORMALIZED_USERNAME").HasColumnOrder(3);
				entity.Property(x => x.Email).HasColumnName("EMAIL").HasColumnOrder(4);
				entity.Property(x => x.NormalizedEmail).HasColumnName("NORMALIZED_EMAIL").HasColumnOrder(5);
				entity.Property(x => x.EmailConfirmed).HasColumnName("EMAIL_CONFIRMED").HasColumnOrder(6);
				entity.Property(x => x.PasswordHash).HasColumnName("PASSWORD_HASH").HasColumnOrder(7);
				entity.Property(x => x.SecurityStamp).HasColumnName("SECURITY_STAMP").HasColumnOrder(8);
				entity.Property(x => x.ConcurrencyStamp).HasColumnName("CONCURRENCY_STAMP").HasColumnOrder(9);
				entity.Property(x => x.PhoneNumber).HasColumnName("PHONENUMBER").HasColumnOrder(10);
				entity.Property(x => x.PhoneNumberConfirmed).HasColumnName("PHONENUMBER_CONFIRMED").HasColumnOrder(11);
				entity.Property(x => x.TwoFactorEnabled).HasColumnName("TWO_FACTOR_ENABLED").HasColumnOrder(12);
				entity.Property(x => x.LockoutEnd).HasColumnName("LOCKOUT_END").HasColumnOrder(13);
				entity.Property(x => x.LockoutEnabled).HasColumnName("LOCKOUT_ENABLED").HasColumnOrder(14);
				entity.Property(x => x.AccessFailedCount).HasColumnName("ACCESS_FAILED_COUNT").HasColumnOrder(15);
			});
			builder.Entity<AppRole>(entity =>
			{
				entity.ToTable("APP_ROLES");

				entity.Property(x => x.Id).HasColumnName("ID").HasColumnOrder(1);
				entity.Property(x => x.Name).HasColumnName("NAME").HasColumnOrder(2);
				entity.Property(x => x.NormalizedName).HasColumnName("NORMALIZED_NAME").HasColumnOrder(3);
				entity.Property(x => x.ConcurrencyStamp).HasColumnName("CONCURRENCY_STAMP").HasColumnOrder(4);
			});
			builder.Entity<IdentityUserRole<Guid>>(entity =>
			{
				entity.ToTable("USER_ROLES");

				entity.Property(x => x.UserId).HasColumnName("USER_ID").HasColumnOrder(1);
				entity.Property(x => x.RoleId).HasColumnName("ROLE_ID").HasColumnOrder(2);
			});
			builder.Entity<IdentityUserClaim<Guid>>(entity =>
			{
				entity.ToTable("USER_CLAIMS");

				entity.Property(x => x.Id).HasColumnName("ID").HasColumnOrder(1);
				entity.Property(x => x.UserId).HasColumnName("USER_ID").HasColumnOrder(2);
				entity.Property(x => x.ClaimType).HasColumnName("CLAIM_TYPE").HasColumnOrder(3);
				entity.Property(x => x.ClaimValue).HasColumnName("CLAIM_VALUE").HasColumnOrder(4);
			});
			builder.Entity<IdentityUserLogin<Guid>>(entity =>
			{
				entity.ToTable("USER_LOGINS");

				entity.Property(x => x.UserId).HasColumnName("USER_ID").HasColumnOrder(1);
				entity.Property(x => x.ProviderKey).HasColumnName("PROVIDER_KEY").HasColumnOrder(2);
				entity.Property(x => x.ProviderDisplayName).HasColumnName("PROVIDER_DISPLAY_NAME").HasColumnOrder(3);
				entity.Property(x => x.LoginProvider).HasColumnName("LOGIN_PROVIDER").HasColumnOrder(4);
			});
			builder.Entity<IdentityRoleClaim<Guid>>(entity =>
			{
				entity.ToTable("ROLE_CLAIMS");

				entity.Property(x => x.Id).HasColumnName("ID").HasColumnOrder(1);
				entity.Property(x => x.RoleId).HasColumnName("ROLE_ID").HasColumnOrder(2);
				entity.Property(x => x.ClaimType).HasColumnName("CLAIM_TYPE").HasColumnOrder(3);
				entity.Property(x => x.ClaimValue).HasColumnName("CLAIM_VALUE").HasColumnOrder(4);
			});
			builder.Entity<IdentityUserToken<Guid>>(entity =>
			{
				entity.ToTable("USER_TOKENS");

				entity.Property(x => x.UserId).HasColumnName("USER_ID").HasColumnOrder(1);
				entity.Property(x => x.LoginProvider).HasColumnName("LOGIN_PROVIDER").HasColumnOrder(2);
				entity.Property(x => x.Name).HasColumnName("NAME").HasColumnOrder(3);
				entity.Property(x => x.Value).HasColumnName("VALUE").HasColumnOrder(4);
			});

			builder.Entity<Tenant>().HasIndex(x => x.Code).IsUnique();

			builder.Entity<AppUser>().HasOne(user => user.Tenant)
									.WithMany(tenant => tenant.AppUsers)
									.HasForeignKey(x => x.TenantId)
									.OnDelete(DeleteBehavior.Restrict);

			builder.Entity<AppRole>().HasOne(role => role.Tenant)
									.WithMany(tenant => tenant.AppRoles)
									.HasForeignKey(x => x.TenantId)
									.OnDelete(DeleteBehavior.Restrict);

			builder.Entity<RefreshToken>().HasOne(token => token.AppUser)
										.WithMany(user => user.RefreshTokens)
										.HasForeignKey(x => x.AppUserId)
										.OnDelete(DeleteBehavior.Cascade);

			builder.Entity<AgreementPartner>().HasOne(partner => partner.Agreement)
											.WithMany(agreement => agreement.AgreementPartners)
											.HasForeignKey(x => x.AgreementId)
											.OnDelete(DeleteBehavior.Restrict);

			builder.Entity<AgreementPartner>().HasOne(agreement => agreement.Partner)
											.WithMany(partner => partner.AgreementPartners)
											.HasForeignKey(x => x.PartnerId)
											.OnDelete(DeleteBehavior.Restrict);

			builder.Entity<AgreementPartner>().HasIndex(agreement => new { agreement.PartnerId, agreement.AgreementId }).IsUnique();

			builder.Entity<Keyword>().HasOne(keyword => keyword.Agreement)
									.WithMany(agreement => agreement.Keywords)
									.HasForeignKey(x => x.AgreementId)
									.OnDelete(DeleteBehavior.Cascade);

			builder.Entity<BusinessTopic>().HasOne(topic => topic.Partner)
										   .WithMany(partner => partner.BusinessTopics)
										   .HasForeignKey(x => x.PartnerId)
										   .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<BusinessTopic>().HasOne(topic => topic.Agreement)
											.WithMany()
											.HasForeignKey(x => x.AgreementId)
											.OnDelete(DeleteBehavior.Restrict);

            builder.Entity<KeywordMatch>().HasOne(keyword => keyword.BusinessTopic)
										.WithMany(topic => topic.KeywordMatches)
										.HasForeignKey(x => x.BusinessTopicId)
										.OnDelete(DeleteBehavior.Cascade);

            builder.Entity<KeywordMatch>().HasOne(match => match.Keyword)
										.WithMany(keyword => keyword.KeywordMatches)
										.HasForeignKey(x => x.KeywordId)
										.OnDelete(DeleteBehavior.Restrict);

            builder.Entity<RiskAnalysis>().HasOne(risk => risk.BusinessTopic)
										.WithOne(topic => topic.RiskAnalysis)
										.HasForeignKey<RiskAnalysis>(x => x.BusinessTopicId)
										.OnDelete(DeleteBehavior.Cascade);

            builder.Entity<RiskAnalysis>().HasOne(risk => risk.Agreement)
										.WithMany(agreement => agreement.RiskAnalyses)
										.HasForeignKey(x => x.AgreementId)
										.OnDelete(DeleteBehavior.Restrict);

             builder.Entity<FinancialStatement>().HasOne(statement => statement.Agreement)
												.WithMany(agreement => agreement.FinancialStatements)
												.HasForeignKey(x => x.AgreementId)
												.OnDelete(DeleteBehavior.Restrict);

             builder.Entity<Forecast>().HasOne(forecast => forecast.FinancialStatement)
									.WithMany(statement => statement.Forecasts)
									.HasForeignKey(x => x.FinancialStatementId)
									.OnDelete(DeleteBehavior.Cascade);

             builder.Entity<ForecastAudit>().HasOne(audit => audit.Forecast)
										.WithOne(forecast => forecast.ForecastAudit)
										.HasForeignKey<ForecastAudit>(x => x.ForecastId)
										.OnDelete(DeleteBehavior.Cascade);
        }
    }
}

