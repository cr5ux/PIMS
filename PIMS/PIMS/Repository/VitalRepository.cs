using Patient_IMS.Data;
using Patient_IMS.Models;

namespace PIMS.Repository
{
    public class VitalRepository
    {
        DataContext dataContext = new DataContext();

        public string NumberOfVitalsTaken(int VisId)
        {
            var count = (from t in dataContext.Vitals
                         where t.VisitationID == VisId
                         select t.VisitationID).Count().ToString();

            return count;

        }



        public List<Vital> VitalsOfPatient(int id)
        {
            List<Vital> LV= new List<Vital>();

            var vitals = dataContext.Vitals.Where(v => v.VisitationID == id).Select(u => u);

            foreach (var v in vitals)
            {
                Vital vital = new Vital();

                vital.Temperature = v.Temperature;
                vital.BloodPressure = v.BloodPressure;
                vital.RespiratoryRate = v.RespiratoryRate;
                vital.HeartRate = v.HeartRate;
                vital.Height= v.Height;
                vital.Weight = v.Weight;
                vital.Time = v.Time;
                vital.Date = v.Date;
                vital.DiagnosisID = v.DiagnosisID;


                LV.Add(vital);
            }


            return LV;
        }
    }
}
