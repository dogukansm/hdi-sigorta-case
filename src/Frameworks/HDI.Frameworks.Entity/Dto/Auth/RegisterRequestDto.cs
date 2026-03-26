using System;
namespace HDI.Frameworks.Entity.Dto.Auth
{
    public class RegisterRequestDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public Guid TenantId { get; set; }
    }
}
