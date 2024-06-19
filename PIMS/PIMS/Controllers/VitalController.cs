using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Patient_IMS.Data;
using Patient_IMS.Models;
using PIMS.Repository;

namespace PIMS.Controllers
{
    public class VitalController : Controller
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly IPasswordHasher<IdentityUser> passwordHasher;

        public VitalController(UserManager<IdentityUser> userManger, IPasswordHasher<IdentityUser> passwordHasher, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManger;
            this.passwordHasher = passwordHasher;
            this.roleManager = roleManager;
        }

        public IActionResult Index()
        {
            VisitationRepository visitationRepository = new VisitationRepository();

            var PVisitation = visitationRepository.PatientsVisitation();

            return View(PVisitation);
        }



        // register then add vitals
        [Authorize (Roles ="Nurse")]
        [HttpGet]
        public IActionResult Register(string id)
        {
            ViewBag.Id = id;
            var ID=int.Parse(id);

            var context = new DataContext();
            Diagnosis diagnosis = new Diagnosis();

            var VID =from v in context.Vitals
                      where v.VisitationID==ID
                      select  v.DiagnosisID ;
       
            if (!VID.Any())
            {
                context.Diagnosis.Add(diagnosis);
                context.SaveChanges();
                ViewBag.DID = context.Diagnosis.Max(i => i.DiagnosisID);
            }
            else if(VID.Any()) 
            {
                ViewBag.DID = VID.FirstOrDefault();
            }


            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Add()
        {
            Vital vital = new Vital();
            var context = new DataContext();

            IdentityUser user = await userManager.GetUserAsync(HttpContext.User);

            vital.DiagnosisID = int.Parse(Request.Form["DiagnosisID"]);
            vital.BloodPressure = Request.Form["BP"];
            vital.RespiratoryRate = Request.Form["RR"];
            vital.Height = int.Parse(Request.Form["Height"]);
            vital.Weight = int.Parse(Request.Form["Weight"]);
            vital.Temperature = int.Parse(Request.Form["Temperature"]);
            vital.HeartRate = int.Parse(Request.Form["HeartRate"]);
            vital.Date=DateOnly.FromDateTime(DateTime.Now);
            vital.Time=TimeOnly.FromDateTime(DateTime.Now);
            vital.MedicalProfessionalsID = user.Id; 
          
            vital.VisitationID= int.Parse(Request.Form["VisitationID"]);
            context.Vitals.Add(vital);
            context.SaveChanges();

            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult CheckVitals(string VisId)
        {

            VitalRepository repository = new VitalRepository();


            return View(repository.VitalsOfPatient(int.Parse(VisId)));


        }
    }
}
