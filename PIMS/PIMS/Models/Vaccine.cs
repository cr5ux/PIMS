using System.ComponentModel.DataAnnotations;

namespace Patient_IMS.Models
{
    public class Vaccine
    {
       [Key] public int VaccineID { get; set; }
        public string VaccineName { get; set; }
        public string VaccineDescription { get; set; }  
        public int Count { get; set; }

        public DateTime RegistrationDate { get; set; }
        public Boolean IsActive { get; set; }

        public List<PatientVaccine> PatientVaccine { get; set; }
    }
}
