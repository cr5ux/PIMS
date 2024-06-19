using System.ComponentModel.DataAnnotations;


namespace PIMS.DTO
{
    public class SignUp
    {

        [Required(ErrorMessage = "Please Enter Medical Professional ID")]
        [Display(Name = "Id")]
        public string Id { get; set; }

        [Required(ErrorMessage = "Please Enter FullName")]
        [Display(Name = "FullName")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Please Enter Medical Profession")]
        [Display(Name = "MedID")]
        public string MedID { get; set; }

        [Required(ErrorMessage = "Please Enter shift")]
        [Display(Name = "ShiftID")]
        public string ShiftID { get; set; }

        [Required(ErrorMessage = "Please Enter Date of Birth")]
        [Display(Name = "DOB")]
        public string DOB { get; set; }

        [Required(ErrorMessage = "Please Enter Date of Birth")]
        [Display(Name = "Gender")]
        public char Gender { get; set; }


        [Required(ErrorMessage = "Please Enter  Years Of Experience")]
        [Display(Name = "YearsOfExperience")]
        public int YearsOfExperience { get; set; }

        [Required(ErrorMessage = "Please Enter Speciality")]
        [Display(Name = "Speciality")]
        public string Speciality { get; set; }

        [Required(ErrorMessage = "Please Enter Phone")]
        [Display(Name = "Phone")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Please Enter Address")]
        [Display(Name = "Address")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Please Enter UserName")]
        [Display(Name = "User Name")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Please Enter your Email")]
        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Please enter a valid Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please Enter Valid Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "Password and confirmation password are not the same")]
        public string ConfirmPassword { get; set; }



    }
}
