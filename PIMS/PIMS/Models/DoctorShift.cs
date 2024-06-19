using Patient_IMS.Models;

namespace PIMS.Models
{
    public class DoctorShift
    {
        public int DoctorShiftID {  get; set; }

        public DateOnly AssignDate { get; set; }

        public string MedicalProfessionalsID { get; set; }
        public MedicalProfessionals MedicalProfessionals { get; set; }

        public int ShiftID { get; set; }
        public Shift Shift { get; set; }

    }
}
