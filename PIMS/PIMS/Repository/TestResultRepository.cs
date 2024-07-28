using Patient_IMS.Data;
using Patient_IMS.Models;
using PIMS.DTO;
using System.Collections;
using System.Collections.Generic;

namespace PIMS.Repository
{
    public class TestResultRepository
    {
        DataContext context = new DataContext();


        ////Tests Ordered
        //public IQueryable testsOrdered()
        //{

        //    var testsOrdered = from TR in context.TestResults
        //                       join T in context.Test
        //                       on TR.TestID equals T.TestID
        //                       join V in context.Vitals
        //                       on TR.DiagnosisID equals V.DiagnosisID
        //                       join Vis in context.Visitations
        //                       on V.VisitationID equals Vis.VisitationID
        //                       join MP in context.MedicalProfessionals
        //                       on Vis.MedicalProfessionalsID equals MP.Id
        //                       join P in context.Patients
        //                       on Vis.PatientID equals P.PatientID
        //                       where TR.Date >= DateOnly.FromDateTime(DateTime.Now.Date.AddDays(-3)) && TR.TestID > 1
        //                       select new { P.FullName, TR.Date, TR.Time, T.TestName, TR.ResultPath, Mp = MP.FullName };
        //    return testsOrdered;

        //}



        public List<TestandMedicationOrdered> TestForWhichDiagnosis(string RoleName)
        {
            List<TestandMedicationOrdered> TM = new List<TestandMedicationOrdered>();


            var test = from Tr in context.TestResults
                       join T in context.Test
                       on Tr.TestID equals T.TestID
                       where T.TestID > 1 && T.TestName.StartsWith(RoleName)
                       select new { Tr.TestID, Tr.DiagnosisID, T.TestName, Tr.TestResultID, Tr.ResultPath };


            var TestandMed = from v in context.Vitals
                             join Vis in context.Visitations
                             on v.VisitationID equals Vis.VisitationID
                             join p in context.Patients
                             on Vis.PatientID equals p.PatientID
                             join T in test
                             on v.DiagnosisID equals T.DiagnosisID
                             where v.Date <= DateOnly.FromDateTime(DateTime.Now)
                             select new { ID = p.PatientID, FullName = p.FullName, v.DiagnosisID, T.TestID, T.TestName, T.TestResultID, T.ResultPath };


            foreach (var v in TestandMed)
            {
                TestandMedicationOrdered TTM = new TestandMedicationOrdered();
                TTM.TestID = v.TestID;
                TTM.TestName = v.TestName;
                TTM.TestResultID = v.TestResultID;
                TTM.DiagnosisID = v.DiagnosisID;
                TTM.ResultPath = v.ResultPath;
                TTM.PatientID = v.ID;
                TTM.PatientName = v.FullName;

                TM.Add(TTM);
            }

            return TM;
        }



        public List<TestandMedicationOrdered> Medication(int TestResultID)
        {
            List<TestandMedicationOrdered> TM = new List<TestandMedicationOrdered>();


            var Medication = from Med in context.TestResults
                             join Test in context.Test
                             on Med.TestID equals Test.TestID
                             where Med.TestResultID == TestResultID
                             select new { Med.ResultPath, Test.TestName, Med.Date, Med.MedicalProfessionalsID, Med.MedicationDescription ,Med.DiagnosisID};


            foreach (var v in Medication)
            {
                TestandMedicationOrdered TTM = new TestandMedicationOrdered();
                TTM.TestName = v.TestName;

                TTM.ResultPath = v.ResultPath;

                TTM.MedicationDescription = v.MedicationDescription;

                TTM.DoneDate = v.Date;

                TTM.DoneBY = v.MedicalProfessionalsID;

                TTM.DiagnosisID= v.DiagnosisID;




                TM.Add(TTM);
            }

            return TM;



        }

        public List<TestandMedicationOrdered> MedicationD(int DiagnosisID)
        {
            List<TestandMedicationOrdered> TM = new List<TestandMedicationOrdered>();

            var Medication = from Med in context.TestResults
                             join Test in context.Test
                             on Med.TestID equals Test.TestID
                             where Med.DiagnosisID == DiagnosisID 
                             select new { Med.ResultPath, Test.TestName, Med.Date, Med.MedicalProfessionalsID, Med.MedicationDescription,Med.DiagnosisID };

            foreach (var v in Medication)
            {
                TestandMedicationOrdered TTM = new TestandMedicationOrdered();
                TTM.TestName = v.TestName;

                TTM.ResultPath = v.ResultPath;

                TTM.MedicationDescription = v.MedicationDescription;

                TTM.DoneDate = v.Date;

                TTM.DoneBY = v.MedicalProfessionalsID;
                
                TTM.DiagnosisID = v.DiagnosisID;




                TM.Add(TTM);
            }

            return TM;
        }

        //Result of Patients of doctor with this Medical ProfessionalID

        public List<TestandMedicationOrdered> ResultOfPatient(string MedID)
        {
            List <TestandMedicationOrdered> TM = new List<TestandMedicationOrdered>();

            var d = from z in context.Vitals
                    where z.Diagnosis.DiagnosisSymptoms != null
                    select new { z.Diagnosis.DiagnosisID, z.Visitation.MedicalProfessionalsID, z.Visitation.Patient.FullName, z.Visitation.Patient.PhoneNumber, z.Visitation.Date };

            var ML = (from s in context.TestResults
                      join r in d
                      on s.DiagnosisID equals r.DiagnosisID
                      where s.ResultPath != null && s.Date <= DateOnly.FromDateTime(DateTime.Now.AddDays(-7)) && s.TestID > 1 && r.MedicalProfessionalsID == MedID
                      select new { s.Date, s.MedicalProfessionalsID, VisDate = r.Date, MedDiag = r.MedicalProfessionalsID, r.FullName, r.PhoneNumber, r.DiagnosisID }).Distinct();
           
            foreach(var m in ML)
            {
                TestandMedicationOrdered T = new TestandMedicationOrdered();

                T.DoneDate = m.Date;
               // T.TestResultID = m.TestResultID;
                T.DoneBY= m.MedicalProfessionalsID;
                //T.MedicationDescription = m.MedicationDescription;
                T.OrderedBy=m.MedDiag;
                T.PatientName=m.FullName;
                T.PhoneNumber = m.PhoneNumber;
                T.VisitationDate = m.VisDate;
                T.DiagnosisID = m.DiagnosisID;
                


                TM.Add(T);

            }

            return TM;
        
        
        
        }

        public int PatientIDFromTRID(int trid)
        {


			var p = (from y in context.TestResults
					 where y.TestResultID == trid
					 select new { y.DiagnosisID }).FirstOrDefault();
			var pt = (from u in context.Vitals
					  where u.DiagnosisID == p.DiagnosisID
					  select new { u.Visitation.PatientID }).FirstOrDefault();

            return pt.PatientID;
        }



    }



    
}
