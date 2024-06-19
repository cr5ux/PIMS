using System.ComponentModel.DataAnnotations;

namespace Patient_IMS.Models
{
    public class TestResult
    {
        [Key]public int TestResultID { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }

        public string? ResultPath { get; set; }

       
        public string? MedicationDescription {  get; set; }



        public int DiagnosisID { get; set; }
        public Diagnosis Diagnosis { get; set; }

        public string? MedicalProfessionalsID { get; set; }
        public MedicalProfessionals? MedicalProfessionals { get; set; }

        public int TestID { get; set; }
        public Test Test { get; set; }
    }
}
