using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Patient_IMS.Data;
using Patient_IMS.Models;
using PIMS.Repository;

namespace PIMS.Controllers
{
    public class DiagnosisController : Controller
    {
        private RoleManager<IdentityRole> roleManager { get; set; }
        private UserManager<IdentityUser> userManager { get; set; }

        public DiagnosisController(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            IdentityUser user = await userManager.GetUserAsync(HttpContext.User);
          

            DiagnosisRepository repository = new DiagnosisRepository();
            

            return View(repository.PatientToDiagnose(user.Id));
        }
       
        public IActionResult Vitals(string id) 
        {

            VitalRepository repository = new VitalRepository();


            return View(repository.VitalsOfPatient(int.Parse(id)));
       
        
        }


        //add Diagnosis
        [Authorize(Roles ="Doctor")]
        [HttpGet]
        public IActionResult Register(string id)
        {
            ViewBag.Idd= id;
            return View();
        }
        [HttpPost]
        public IActionResult Add()
        {
            var context = new DataContext();
            Diagnosis diagnosis = new Diagnosis();

            diagnosis.DiagnosisID = int.Parse(Request.Form["DiagnosisID"]);
            diagnosis.DiagnosisSymptoms = Request.Form["DiagnosisSymptoms"];
            context.Diagnosis.Update(diagnosis); 

            context.SaveChanges();

            return RedirectToAction("AddDiagnosisTest", "TestResult",new {DID = diagnosis.DiagnosisID });
        }

        
        public IActionResult Medical(string id)
        {
            ViewBag.id = id;


          
            return View();
        }

    }
}
