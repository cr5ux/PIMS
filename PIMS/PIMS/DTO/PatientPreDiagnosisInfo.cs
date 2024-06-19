namespace PIMS.DTO
{
    public class PatientPreDiagnosisInfo
    {
        public int PatientID { get; set; }

        public string PatientName { get; set; }

        public string PhoneNumber {  get; set; }

        public DateOnly DOB {  get; set; }

        public int DiagnosisID { get; set; }

        public int VisitationID { get; set; }

        public DateOnly VisitationDate { get; set; }

        public string DiagnosisDoctor {  get; set; }

        public string DiagnosisSymptoms { get; set; }
    }
}
