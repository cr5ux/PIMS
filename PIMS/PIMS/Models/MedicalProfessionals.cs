using Microsoft.AspNetCore.Identity;
using PIMS.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Patient_IMS.Models
{
    public class MedicalProfessionals: IdentityUser
    {

        public string FullName { get; set; }
        public DateOnly DateofBirth { get; set; }

        public char Gender { get; set; }
        public DateTime RegistrationDate { get; set; }
        public int YearsOfExperience { get; set; } 

        public string Speciality { get; set; } 

        public List<Visitation> Visitations { get; set; }
        public List<Vital> Vital { get; set; }
        public List<TestResult> TestResult { get; set; }
        public List<PatientVaccine> PatientVaccine { get;set; }
        public List<Message> Message { get; set; }
        public List<DoctorShift> DoctorShifts { get; set; }



    }
}
