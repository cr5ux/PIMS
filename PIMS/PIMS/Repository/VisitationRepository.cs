using Microsoft.AspNetCore.Mvc;
using Patient_IMS.Data;
using Patient_IMS.Models;
using PIMS.DTO;
using System.Net.Security;

namespace PIMS.Repository
{
    public class VisitationRepository
    {
        DataContext dataContext = new DataContext();

        //patient Visitation information from visitation id and as such


        public List<PatientVisitation>  PatientsVisitation()
        {
            //patients on Visitaion list
            List<PatientVisitation> PV = new List<PatientVisitation> ();

            //var patients = from v in dataContext.Visitations
            //               join p in dataContext.Patients
            //               on v.PatientID equals p.PatientID
            //               where v.Date == DateOnly.Now.Date
            //               select new { p.PatientID, p.FullName, p.Email, v.VisitationID,name=v.MedicalProfessionals.FullName };

            var patients = from v in dataContext.Visitations
                           where v.Date == DateOnly.FromDateTime(DateTime.Now)
                           select new { v.PatientID, v.VisitationID,v.Patient.FullName,v.Patient.Email, name = v.MedicalProfessionals.FullName,v.IsScheduled };

            foreach (var p in patients)
            {
                PatientVisitation pVisitation = new PatientVisitation();

                pVisitation.PatientID = p.PatientID;
                pVisitation.PatientName=p.FullName;
                pVisitation.Email = p.Email;
                pVisitation.VisitationID = p.VisitationID;
                pVisitation.Doctor = p.name;

                PV.Add(pVisitation);

            }
            return PV;
        }

        public List<PatientVisitation> PatientsVisitationExcept()
        {
            //patients on Visitaion list
            List<PatientVisitation> PV = new List<PatientVisitation>();

   

            var t = from v in dataContext.Vitals
                    select new {v.VisitationID};

            var d = from v in dataContext.Visitations
                    select new {v.VisitationID};

            var vit = (d.Except(t)).ToList();

            var patients = (from v in dataContext.Visitations
                           join vv in vit
                           on v.VisitationID equals vv.VisitationID
                           where v.Date == DateOnly.FromDateTime(DateTime.Now)
                           select new { v.PatientID, v.VisitationID, v.Patient.FullName, v.Patient.Email, name = v.MedicalProfessionals.FullName }).ToList();

            foreach (var p in patients)
            {
                PatientVisitation pVisitation = new PatientVisitation();

                pVisitation.PatientID = p.PatientID;
                pVisitation.PatientName = p.FullName;
                pVisitation.Email = p.Email;
                pVisitation.VisitationID = p.VisitationID;
                pVisitation.Doctor = p.name;

                PV.Add(pVisitation);

            }
            return PV;
        }

        public Visitation VisitationsFromID(int id)
        {
            var visitation = (from v in dataContext.Visitations
                             where v.VisitationID == id
                             select new { v.VisitationID, v.PatientID, v.VisitDescription, v.MedicalProfessionalsID }).FirstOrDefault();

            
                Visitation V = new Visitation();

                V.VisitationID=visitation.VisitationID;
                V.PatientID =visitation.PatientID;
                V.VisitDescription =visitation.VisitDescription;
                V.MedicalProfessionalsID =visitation.MedicalProfessionalsID;

                
         
            return V;
        }
 

        public List<PatientSchedule> PatientSchedule(int patientID)
        {
            List<PatientSchedule> PSL = new List<PatientSchedule>();

            var P = from vis in dataContext.Visitations
                    where vis.Date > DateOnly.FromDateTime(DateTime.Now) && vis.PatientID == patientID
                    select new {vis.PatientID, vis.MedicalProfessionalsID, vis.VisitationID, vis.VisitDescription,vis.Date};
            foreach(var v in P)
            {
                PatientSchedule p = new PatientSchedule();

                p.PatientID = v.PatientID;
                p.MedicalProfessionalsID = v.MedicalProfessionalsID;
                p.VisitationID=v.VisitationID;
                p.VisitDescription = v.VisitDescription;
                p.Date= v.Date.ToString();

                PSL.Add(p);
            }
            return PSL ;

        }



       
    }
}
