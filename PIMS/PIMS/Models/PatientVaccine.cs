using System.ComponentModel.DataAnnotations;

namespace Patient_IMS.Models
{
    public class PatientVaccine
    {
       [Key] public int PatientVaccineID { get; set; }

        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }


        public string? MedicalProfessionalsID { get; set; }
        public MedicalProfessionals? MedicalProfessionals { get; set; }

        public int PatientID { get; set; }
        public Patient Patient { get; set; }

        public int VaccineID { get; set; }
        public Vaccine Vaccine { get; set; }

    }
}
