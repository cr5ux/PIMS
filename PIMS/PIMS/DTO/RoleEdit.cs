using Microsoft.AspNetCore.Identity;

namespace WebApplication4.DTO
{
    public class RoleEdit
    {
        public IdentityRole Role { get; set; }
        public List<IdentityUser> Members {  get; set; }
        public List<IdentityUser> NonMembers {  get; set; }

    }
}
