using Patient_IMS.Data;
using PIMS.DTO;

namespace PIMS.Repository
{
    public class DiagnosisRepository
    {
        DataContext context = new DataContext();
        //diagnosis info


        public  List<PatientPreDiagnosisInfo> PatientToDiagnose(string medid)
        {
            List<PatientPreDiagnosisInfo> LL = new List<PatientPreDiagnosisInfo>();

            var Diagnosis = from v in context.Vitals
                            join Vis in context.Visitations    //patient dignosis id visitation id and vitals for the doctor that logged in
                            on v.VisitationID equals Vis.VisitationID
                            join p in context.Patients 
                            on Vis.PatientID equals p.PatientID
                            where Vis.Date == DateOnly.FromDateTime(DateTime.Now) && Vis.MedicalProfessionalsID == medid
                            select new {  p.PatientID,  p.FullName, DOB = p.DateofBirth,  Vis.VisitationID, v.DiagnosisID,v.Diagnosis.DiagnosisSymptoms };


            //Group the results in according to Visitation ID

            foreach (var v in Diagnosis)
            {
                PatientPreDiagnosisInfo l = new PatientPreDiagnosisInfo();
                l.PatientID = v.PatientID;
                l.PatientName = v.FullName;
                l.DOB = v.DOB;
                l.VisitationID = v.VisitationID;
                l.DiagnosisID =v.DiagnosisID;
                l.DiagnosisSymptoms =v.DiagnosisSymptoms;

                LL.Add(l);

            }

            return LL;


        }

        public List<PatientPreDiagnosisInfo> PToDiagnose(int patid)
        {
            List<PatientPreDiagnosisInfo> LL = new List<PatientPreDiagnosisInfo>();

            //var Diagnosis = from v in context.Vitals
            //                join Vis in context.Visitations
            //                on v.VisitationID equals Vis.VisitationID
            //                join p in context.Patients
            //                on Vis.PatientID equals p.PatientID   //patient dignosis id visitation id and vitals -> Diagnosis rep
            //                join D in context.Diagnosis
            //                on v.DiagnosisID equals D.DiagnosisID
            //                where Vis.PatientID == patid
            //                select new { v.DiagnosisID, Vis.Date, Vis.MedicalProfessionalsID };

            var rr = (from v in context.Vitals
                     where v.Visitation.PatientID == patid
                     select new { v.DiagnosisID, v.Visitation.Date, v.Visitation.MedicalProfessionals.FullName }).Distinct();

            foreach (var v in rr)
            {
                PatientPreDiagnosisInfo l = new PatientPreDiagnosisInfo();
        
                l.DiagnosisID = v.DiagnosisID;
                l.VisitationDate = v.Date;
                l.DiagnosisDoctor = v.FullName;
                LL.Add(l);

            }

            return LL;


        }
    }
}
