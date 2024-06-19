using System.ComponentModel.DataAnnotations;

namespace WebApplication4.DTO
{
    public class SignIn
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

      
    }
}
