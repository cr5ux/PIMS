using Microsoft.AspNetCore.Identity;
using PIMS.Models;
using System.ComponentModel.DataAnnotations;


namespace Patient_IMS.Models
{
    public class Patient
    {
       [Key] public int PatientID { get; set; }
        public string FullName { get; set; }
        public DateOnly DateofBirth { get; set; }
        public string PhoneNumber { get; set; }
        public string EmergencyContact { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string Address { get; set; }
        public string Password { get; set; }

        public char Gender { get; set; }
        public DateTime RegistrationDate { get; set; }


        public List<PatientVaccine> PatientVaccine { get; set; }
        public List<Visitation> Visitation { get; set; }


        public List<Message> Message { get; set; }
    }
}
