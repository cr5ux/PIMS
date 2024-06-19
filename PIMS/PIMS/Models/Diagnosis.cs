using System.ComponentModel.DataAnnotations;

namespace Patient_IMS.Models
{
    public class Diagnosis
    {
        [Key]public int DiagnosisID { get; set; }
        public string? DiagnosisSymptoms { get; set; }



        public List<Vital> Vital { get; set; }
        public List<TestResult> TestResult { get; set; }

        
    }
}
