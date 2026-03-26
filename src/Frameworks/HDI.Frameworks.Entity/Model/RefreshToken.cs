using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HDI.Frameworks.Core.Entity;

namespace HDI.Frameworks.Entity.Model
{
    [Table("REFRESH_TOKENS")]
    public class RefreshToken : BaseEntity
    { 
        [Column("APP_USER_ID", Order = 1)]
        public Guid AppUserId { get; set; }

        [Column("TOKEN", Order = 2)]
        public string Token { get; set; }

        [Column("EXPIRES_AT", Order = 3)]
        public DateTime ExpiresAt { get; set; }

        [Column("IS_REVOKED", Order = 5)]
        public bool IsRevoked { get; set; } = false;

        public virtual AppUser AppUser { get; set; }
    }
}

