namespace PIMS.Models
{
    public class ShiftDetails
    {
        public int ShiftDetailsID { get; set; }

        public int DateOfTheWeek {  get; set; } 

        public TimeOnly StartingTime {  get; set; }

        public TimeOnly EndingTime {  get; set; }


        public int ShiftID { get; set; }
        public Shift Shift { get; set; }

    }
}
