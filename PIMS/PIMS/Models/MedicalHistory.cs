using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Patient_IMS.Models
{
    public class MedicalHistory
    {
        [Key]public int MedicalHistoryID { get; set; }
        public  string question1 { get; set; }
        public string question2 { get; set; }

        public int PatientID { get; set; }
        public Patient Patient { get; set; }
        
       
    }
}
