using System;
namespace HDI.Frameworks.Core.Security
{
	public class JwtOptions
	{
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public string SecretKey { get; set; }
        public int ExpireMinutes { get; set; }
        public int RefreshTokenExpireDays { get; set; }
    }
}

