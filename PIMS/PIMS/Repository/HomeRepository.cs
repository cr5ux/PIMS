using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Patient_IMS.Data;
using Patient_IMS.Models;
using PIMS.DTO;

namespace PIMS.Repository
{
    public class HomeRepository
    {
        DataContext context = new DataContext();

        public UserManager<IdentityUser> userManager { get; set; }


        public async Task<MedicalDashboard> BasicInformation()
        {
            MedicalDashboard MD = new MedicalDashboard();

            /* Count list*
             
              0 - Patients
              1 - Doctors
              2 - Tests with a button to check// the test list
              3 - Vaccines with a button to check the vaccine list
              4 - Receptionist
              5 - Laboratories
              6 - Radiologist
              7 - Nurses
            */

            List<int> count = new List<int>();

            count.Add(context.Patients.Count());


            //var Dl = await userManager.GetUsersInRoleAsync("Doctor");
            //count.Add( Dl.Count()); //>>
            count.Add(context.MedicalProfessionals.Count());

            count.Add(context.Test.Where(x => x.IsActive).Count());
            count.Add(context.Vaccines.Where(x => x.IsActive).Count());


            MD.count = count;

            /* Monthly Diagnosed patients*/

            List<int> MonthlyDiagPatients = new List<int>();

            MonthlyDiagPatients.Add(context.Visitations.Where(x => x.Date.Month == 01 && x.Date.Year == DateTime.Now.Year).Count());
            MonthlyDiagPatients.Add(context.Visitations.Where(x => x.Date.Month == 02 && x.Date.Year == DateTime.Now.Year).Count());
            MonthlyDiagPatients.Add(context.Visitations.Where(x => x.Date.Month == 03 && x.Date.Year == DateTime.Now.Year).Count());
            MonthlyDiagPatients.Add(context.Visitations.Where(x => x.Date.Month == 04 && x.Date.Year == DateTime.Now.Year).Count());
            MonthlyDiagPatients.Add(context.Visitations.Where(x => x.Date.Month == 05 && x.Date.Year == DateTime.Now.Year).Count());
            MonthlyDiagPatients.Add(context.Visitations.Where(x => x.Date.Month == 06 && x.Date.Year == DateTime.Now.Year).Count());
            MonthlyDiagPatients.Add(context.Visitations.Where(x => x.Date.Month == 07 && x.Date.Year == DateTime.Now.Year).Count());
            MonthlyDiagPatients.Add(context.Visitations.Where(x => x.Date.Month == 08 && x.Date.Year == DateTime.Now.Year).Count());
            MonthlyDiagPatients.Add(context.Visitations.Where(x => x.Date.Month == 09 && x.Date.Year == DateTime.Now.Year).Count());
            MonthlyDiagPatients.Add(context.Visitations.Where(x => x.Date.Month == 10 && x.Date.Year == DateTime.Now.Year).Count());
            MonthlyDiagPatients.Add(context.Visitations.Where(x => x.Date.Month == 11 && x.Date.Year == DateTime.Now.Year).Count());
            MonthlyDiagPatients.Add(context.Visitations.Where(x => x.Date.Month == 12 && x.Date.Year == DateTime.Now.Year).Count());

            MD.MonthlyDiagPatients = MonthlyDiagPatients;
            /* Weekly Diagnoses Patients */


            List<int> WeeklyDiagPatients = new List<int>(); //??


            //WeeklyDiagPatients.Add(context.Visitations.Where(x => (Int32)x.Date.DayOfWeek ==(Int32) DayOfWeek.Monday  && x.Date.Year == DateTime.Now.Year).Count());
            //WeeklyDiagPatients.Add(context.Visitations.Where(x => (Int32)x.Date.DayOfWeek == 03 && x.Date.Year == DateTime.Now.Year).Count());
            //WeeklyDiagPatients.Add(context.Visitations.Where(x => (Int32)x.Date.DayOfWeek == 04 && x.Date.Year == DateTime.Now.Year).Count());
            //WeeklyDiagPatients.Add(context.Visitations.Where(x => (Int32)x.Date.DayOfWeek == 05 && x.Date.Year == DateTime.Now.Year).Count());
            //WeeklyDiagPatients.Add(context.Visitations.Where(x => (Int32)x.Date.DayOfWeek == 06 && x.Date.Year == DateTime.Now.Year).Count());
            //WeeklyDiagPatients.Add(context.Visitations.Where(x => (Int32)x.Date.DayOfWeek == 07 && x.Date.Year == DateTime.Now.Year).Count());
            //WeeklyDiagPatients.Add(context.Visitations.Where(x => (Int32)x.Date.DayOfWeek == 01 && x.Date.Year == DateTime.Now.Year).Count());


            //List<MedicalProfessionals> Med = new List<MedicalProfessionals>();

            //int v = (int)DateTime.Now.DayOfWeek;

            //var TodayShift = context.ShiftDetail.Where(x => x.DateOfTheWeek == v).Select(x => x.ShiftID);

            //foreach (var m in TodayShift)
            //{
            //    var Meds = (from MP in context.DoctorShift
            //                where MP.ShiftID == m
            //                select MP).ToList();
            //    // Med.Add(Meds);
            //}
            MD.WeeklyDiagPatients = WeeklyDiagPatients;
            //MD.AvailableDoc = Meds;
            return MD;
        }



        public async Task<PateintDashboard> BasicpatientInformation(int patientID)
        {

            PateintDashboard PD = new PateintDashboard();

            VisitationRepository visitationRepository = new VisitationRepository();

            var l = visitationRepository.PatientSchedule(patientID);
            PD.patientSchedules = l;

            var m= context.Message.Where(x => x.PatientID == patientID && x.Datetime >= DateTime.Now.AddDays(-3)).ToList();
            PD.messages=m;


            return PD;
        }
    }
}
