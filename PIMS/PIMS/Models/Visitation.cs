using System.ComponentModel.DataAnnotations;

namespace Patient_IMS.Models
{
    public class Visitation
    {

        [Key]
        public int  VisitationID { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }
        public string VisitDescription { get; set; }
        public Boolean IsScheduled { get; set; }


        public List<Vital> Vitals { get; set; }

        public int PatientID { get; set; }
        public Patient Patient { get; set; }

        public string MedicalProfessionalsID { get; set; }
        public MedicalProfessionals MedicalProfessionals { get; set; }
    }
}
