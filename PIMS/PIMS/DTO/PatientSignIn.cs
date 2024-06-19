using System.ComponentModel.DataAnnotations;

namespace PIMS.DTO
{
    public class PatientSignIn
    {


        [Required]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
