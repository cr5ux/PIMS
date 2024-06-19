using PIMS.Models;

namespace PIMS.DTO
{
    public class PateintDashboard
    {
        public List<PatientSchedule> patientSchedules {  get; set; }
        public List<Message> messages { get; set; }
    }
}
