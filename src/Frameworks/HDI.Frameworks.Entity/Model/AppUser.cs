using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace HDI.Frameworks.Entity.Model
{
    [Table("APP_USERS")]
    public class AppUser : IdentityUser<Guid>
    {
        [Column("TENANT_ID", Order = 1)]
        public Guid TenantId { get; set; }

        [Column("FIRSTNAME", Order = 2)]
        public string Firstname { get; set; }

        [Column("LASTNAME", Order = 3)]
        public string Lastname { get; set; }

        [Column("STATUS", Order = 96)]
        public bool Status { get; set; } = true;

        [Column("CREATED_AT", Order = 97)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("UPDATED_AT", Order = 98)]
        public DateTime? UpdatedAt { get; set; }

        [Column("IS_DELETED", Order = 99)]
        public bool IsDeleted { get; set; } = false;

        public virtual Tenant Tenant { get; set; }
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; }
    }
}

