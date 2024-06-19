using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Patient_IMS.Models
{
    public class Vital
    {
        [Key]public int VitalID { get; set; }

        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }

        public int Height { get; set; }
        public int Weight { get; set; }
        
        public string BloodPressure { get; set; }
        public string RespiratoryRate { get; set; } 
        public int Temperature { get; set; }    
        public int HeartRate { get; set; }


        public int DiagnosisID { get; set; }
        public Diagnosis Diagnosis { get; set; }

        public string MedicalProfessionalsID { get; set; }
        public MedicalProfessionals MedicalProfessionals { get; set; }


      
        public int VisitationID { get; set; }
    
        public Visitation Visitation { get; set; }


    }
}
