namespace PIMS.DTO
{
    public class PatientSchedule
    {    
        public int PatientID{ get; set; }
        public string VisitDescription { get; set; }
        public string MedicalProfessionalsID { get; set; }
        public string Date {  get; set; }
        public int VisitationID { get; set; }
    }
}
