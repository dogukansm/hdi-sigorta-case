using System;

namespace HDI.Frameworks.Entity.Dto.Auth
{
    public class UpdateProfileRequestDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }
}
