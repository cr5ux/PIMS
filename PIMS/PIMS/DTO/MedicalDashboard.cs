using Patient_IMS.Models;

namespace PIMS.DTO
{
    public class MedicalDashboard
    {

        public List<int> count { get; set; }
        /*
           0 - Patients
           1 - Doctors
           2 - Tests with a button to check the test list
           3 - Vaccines with a button to check the vaccine list
           4 - Receptionist
           5 - Laboratories
           6 - Radiologist
           7 - Nurses
        */

        public List<int> MonthlyDiagPatients { get; set; }

        public List<int> WeeklyDiagPatients { get; set; }

        public List<MedicalProfessionals> AvailableDoc { get; set; }




    }
}
