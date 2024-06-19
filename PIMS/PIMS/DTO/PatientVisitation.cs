namespace PIMS.DTO
{
    public class PatientVisitation
    {
        public int VisitationID { get; set; }

        public int PatientID { get; set; }

        public string PatientName { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public string Doctor { get; set; }

        public string isScheduled { get; set; }

    }
}
