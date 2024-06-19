namespace PIMS.DTO
{
    public class ShiftInfo
    {
        public int ShiftID { get; set; }

        public string ShiftName { get; set; }

        public string ShiftDescription { get; set; }

        public List<int> DayOfWeek {  get; set; }
        
        public List<TimeOnly> StartingTime { get; set; }

        public List<TimeOnly> EndingTime { get; set; }  
    }
}
