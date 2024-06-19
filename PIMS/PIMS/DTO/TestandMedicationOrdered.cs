namespace PIMS.DTO
{
    public class TestandMedicationOrdered
    {

        public int TestResultID { get; set; }

        public DateOnly DoneDate { get; set; }

        public string? ResultPath { get; set; }

        public string? MedicationDescription { get; set; }

        public int TestID { get; set; }

        public string TestName { get; set; }    

        public string DoneBY { get; set; }

        public string OrderedBy { get; set; }

        public int DiagnosisID { get; set; }

        public int PatientID { get; set; }

        public string PatientName { get; set; }

        public string PhoneNumber { get; set; }

        public DateOnly VisitationDate { get; set; }





    }
}
