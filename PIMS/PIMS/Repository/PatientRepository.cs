using Microsoft.AspNetCore.Mvc;
using Patient_IMS.Data;
using Patient_IMS.Models;

namespace PIMS.Repository
{
    public class PatientRepository
    {
        DataContext context = new DataContext();
        //patient information and medical history
        
        public List<MedicalHistory> MedicalHistory(int id)
        {
            List<MedicalHistory> MH = new List<MedicalHistory>();

           var medical = from med in context.MedicalHistory //patient medical History ->patient rep
                          where med.PatientID == id
                          select med;

            foreach (var med in medical)
            {
                MedicalHistory medicalHistory = new MedicalHistory();
                medicalHistory.PatientID = med.PatientID;
                medicalHistory.question1 = med.question1;
                medicalHistory.question2 = med.question2;   

                MH.Add(medicalHistory);
            }

            return MH;

        }

        public List<Patient> Patients(int id)
        {
            List<Patient> PL = new List<Patient>();

            var patient = from p in context.Patients //pateint basic info ->patient rep
                          where p.PatientID == id
                          select new { p.FullName };

            foreach (var p in patient)
            {
                Patient pat = new Patient();

                pat.FullName = p.FullName;

                PL.Add(pat);
            }

            return PL;
        }
        public List<Patient> AllPatients()
        {
            var PL = new List<Patient>();

			var patients = from p in context.Patients
						   select new { p.PatientID, p.FullName, p.Email, p.DateofBirth, p.PhoneNumber };

            foreach(var pat in patients)
            {
                Patient p = new Patient();
                p.FullName = pat.FullName;
                p.PatientID = pat.PatientID;
                p.Email= pat.Email;
                p.DateofBirth = pat.DateofBirth;
                p.PhoneNumber = pat.PhoneNumber;

                PL.Add(p);
            }

			return PL;
        }

        public List<Patient> patientFromUsername(string FullName)
        {
            var patient = new List<Patient>();
         
            //var p = (from pat in context.Patients
            //        where pat.Username == username
            //        select new { pat.PatientID, pat.FullName, pat.Email, pat.DateofBirth, pat.PhoneNumber }).FirstOrDefault();

            var p = context.Patients.Where(x => x.FullName.Contains(FullName));

            if(p!=null)
            { 
                foreach(var pp in p)
                {
                    var pat = new Patient();

                    pat.FullName = pp.FullName;
                    pat.Email = pp.Email;
                    pat.PatientID = pp.PatientID;
                    pat.PhoneNumber = pp.PhoneNumber;

                    patient.Add(pp);
                }
            
            }

            return patient;
        }
    }
}
