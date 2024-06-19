using Patient_IMS.Models;

namespace PIMS.Models
{
    public class Shift
    {
       public int ShiftID { get; set; }

       public string ShiftName {  get; set; }

       public string ShiftDescription {  get; set; }



        public List<DoctorShift> DoctorShift { get; set; }
        public List<ShiftDetails> ShiftDetail { get; set; }
    }
}
