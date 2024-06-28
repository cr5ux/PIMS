using Patient_IMS.Data;
using PIMS.DTO;
using System.Text.RegularExpressions;

namespace PIMS.Repository
{
    public class ShiftRepository
    {
        DataContext dataContext = new DataContext();

        public DoctorShiftDetails ShiftInformation(string MedID)
        {


            List<int> Date = new List<int>();

            List<TimeOnly> StartingTime = new List<TimeOnly>();

            List<TimeOnly> EndingTime = new List<TimeOnly>(); 
        
            var detail = from d in dataContext.DoctorShift
                         join s in dataContext.ShiftDetail
                         on d.ShiftID equals s.ShiftID 
                         where d.MedicalProfessionalsID == MedID
                         select new {d.ShiftID, d.MedicalProfessionals, s.StartingTime, s.EndingTime ,s.DateOfTheWeek};

            DoctorShiftDetails DS = new DoctorShiftDetails();

            foreach (var d in  detail)
            {
                DS.MD = d.MedicalProfessionals;
                StartingTime.Add(d.StartingTime);
                EndingTime.Add(d.EndingTime);    
                Date.Add(d.DateOfTheWeek);
            }
     
            DS.DateOfTheWeek = Date;
            DS.StartingTime = StartingTime;
            DS.EndingTime = EndingTime;

             return DS;


        }


       //Number of  patients  from Medical Professional ID  
        public int returnNumberOfPatients(string MedID)
        {

            var detail = from d in dataContext.DoctorShift
                         join s in dataContext.ShiftDetail
                         on d.ShiftID equals s.ShiftID
                         where d.MedicalProfessionalsID == MedID
                         select new { s.StartingTime, s.EndingTime, s.DateOfTheWeek };

            var date = DateTime.Now.DayOfWeek;
            var time = TimeOnly.FromDateTime(DateTime.Now);

            
            var span=0;
            foreach (var d in detail)
            {
                if (d.DateOfTheWeek == (Int32)date  && (d.StartingTime <= time && d.EndingTime > time))
                {
                    span = int.Parse((d.EndingTime.Hour - d.StartingTime.Hour).ToString()) * 3;
                    break;

                }
                else
                {
                    span = -1;

                }

            }

         

            return span;
        }
        public int returnNumberOfPatients(string MedID, DateTime Date)
        {

            var detail = from d in dataContext.DoctorShift
                         join s in dataContext.ShiftDetail
                         on d.ShiftID equals s.ShiftID
                         where d.MedicalProfessionalsID == MedID
                         select new { s.StartingTime, s.EndingTime, s.DateOfTheWeek };

            var date = Date.DayOfWeek;
            var time = TimeOnly.FromDateTime(Date);


            var span = 0;
            foreach (var d in detail)
            {
                if (d.DateOfTheWeek == (Int32)date  && (d.StartingTime.CompareTo(time)==-1 && d.EndingTime.CompareTo(time) >0))
                {
                    span = int.Parse((d.EndingTime.Hour - d.StartingTime.Hour).ToString()) * 3;
                    break;

                }
                else
                {
                    span = -1;

                }

            }



            return span;
        }
    }


}
