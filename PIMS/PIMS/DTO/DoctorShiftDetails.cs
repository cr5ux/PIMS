using Patient_IMS.Models;

namespace PIMS.DTO
{
    public class DoctorShiftDetails
    {
        
        public string MedicalProfessionalsID { get; set; }
        public MedicalProfessionals MD { get; set; }

        public List<int> DateOfTheWeek { get; set; }

        public List<TimeOnly> StartingTime { get; set; }

        public List<TimeOnly> EndingTime { get; set; }

       

        
    }
}
