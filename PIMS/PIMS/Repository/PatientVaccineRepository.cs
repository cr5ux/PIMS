using Patient_IMS.Data;
using Patient_IMS.Models;
using PIMS.DTO;
using System;

namespace PIMS.Repository
{
    public class PatientVaccineRepository
    {
        //list of vaccines and patient vaccine inofrmation

        DataContext context = new DataContext();

        public List<PatientVaccination> Vaccinetaken(int id)
        {//by a patient
            List<PatientVaccination> LV = new List<PatientVaccination>();

            var vaccine = from v in context.PatientVaccines
                          where v.PatientID == id
                          select new
                          {
                              v.Vaccine.VaccineName,
                              v.MedicalProfessionals.FullName
                                
                     };

            foreach ( var v in vaccine )
            {
                PatientVaccination vac = new PatientVaccination();
                vac.VaccineName=v.VaccineName;
                vac.MedicalProfessionalsID = v.FullName;

                LV.Add(vac);
            }

            return LV;
        }

        //patients on the Vaccination List
        public List<PatientVaccination> VaccineToTake()
        { 
			List<PatientVaccination> PV = new List<PatientVaccination>();


            var vaccine = from v in context.PatientVaccines
                          where v.Date <= DateOnly.FromDateTime(DateTime.Now)
            select new
                          {
                              v.Patient.PatientID,
                              v.Patient.FullName,
                              v.Patient.Email,
                              name = v.MedicalProfessionals.FullName,
                              v.Vaccine.VaccineName,
                              v.PatientVaccineID
                          };

            foreach ( var v in vaccine )
            {
				PatientVaccination patientVaccination = new PatientVaccination();
                
                patientVaccination.PatientID = v.PatientID;
                patientVaccination.PatientName = v.FullName;
                patientVaccination.MedicalProfessionalsID = v.name;
                patientVaccination.Email= v.Email;
                patientVaccination.VaccineName=v.VaccineName;
                patientVaccination.PatientvaccinationID = v.PatientVaccineID;

                PV.Add( patientVaccination );
			}


            return PV;
		}




        public List<Vaccine> VaccineFromName(string name)
        {
            var VL = new List<Vaccine>();
          
            //var p = (from vac in context.Vaccines
            //         where vac.VaccineName == name
            //         select new { vac.VaccineName, vac.VaccineDescription,vac.Count,vac.IsActive });
            var p = context.Vaccines.Where(x => x.VaccineName.Contains(name));

            foreach (var vaccine in p)
            {

                var V = new Vaccine();

                V.VaccineName=vaccine.VaccineName;
                V.VaccineDescription=vaccine.VaccineDescription;
                V.Count=vaccine.Count;
                V.IsActive=vaccine.IsActive;

                VL.Add(V);
            }

            return VL;
        }



        public int CountVaccine(int id)
        {

            var p = context.PatientVaccines.Where(x => x.VaccineID == id).Count();

            if(p < context.Vaccines.Where(x => x.VaccineID==id).Count())
            {
                return 1;
            }
            else if (p>=0)
            {
                return 0;
            }
     



            return 0;
        }

    }
}
