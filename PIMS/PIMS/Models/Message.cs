using Patient_IMS.Models;

namespace PIMS.Models
{
    public class Message
    {
        public int MessageID { get; set; }

        public string MessageDescription { get; set; }

        public DateTime Datetime { get; set; }


        public int PatientID { get; set; }
        public Patient Patient { get; set; }

        public string MedicalProfessionalsID { get; set; }
        public MedicalProfessionals MedicalProfessionals { get; set; }
    }
}
