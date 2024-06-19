using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Patient_IMS.Data;
using Patient_IMS.Models;
using PIMS.Repository;

namespace PIMS.Controllers
{
    public class PatientVaccineController : Controller
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly IPasswordHasher<IdentityUser> passwordHasher;
        private readonly SignInManager<IdentityUser> signInManager;

        public PatientVaccineController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManger, IPasswordHasher<IdentityUser> passwordHasher, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManger;
            this.passwordHasher = passwordHasher;
            this.roleManager = roleManager;
            this.signInManager = signInManager;
        }
        public IActionResult Index()
        {
            PatientVaccineRepository patientVaccineRepository = new PatientVaccineRepository();

            
            return View(patientVaccineRepository.VaccineToTake());
        }

        
        [HttpGet]
        public IActionResult Add(string id)
        {
            ViewBag.Id = id;
            var context = new DataContext();

          
            return View(context.Vaccines.Where(x => x.IsActive));
        }
        [HttpGet]
        public IActionResult VaccineSchedule(string id)
        {
            ViewBag.Id = id;
            var context = new DataContext();
            return View(context.Vaccines.Where(x => x.IsActive));
        }



        [HttpPost]
        public async Task<IActionResult> Add()
        {
            var context = new DataContext();
            PatientVaccineRepository patientVaccineRepository = new PatientVaccineRepository();
            if(patientVaccineRepository.CountVaccine(int.Parse(Request.Form["VaccineID"])) ==0)
            {
                Vaccine vaccine = new Vaccine();
                vaccine = context.Vaccines.Find(int.Parse(Request.Form["VaccineID"]));
                vaccine.IsActive = false;
                
                context.Update(vaccine);
                context.SaveChanges();
                ModelState.AddModelError("Error message", "No more of this  Vaccine Available!");

            }
            else if (patientVaccineRepository.CountVaccine(int.Parse(Request.Form["VaccineID"])) == 1)
            {
                IdentityUser user = await userManager.GetUserAsync(HttpContext.User);

               
                PatientVaccine patientVac = new PatientVaccine();
                patientVac.Date = DateOnly.FromDateTime(DateTime.Now);
                patientVac.PatientID = int.Parse(Request.Form["PatientID"]);
                patientVac.VaccineID = int.Parse(Request.Form["VaccineID"]);

                context.PatientVaccines.Add(patientVac);
                context.SaveChanges();
                return RedirectToAction("Index", "Visitation");
            }

            return View();
           
        }



        [Authorize (Roles ="Nurse")]
        public async Task<IActionResult> AddMed(string id) 
        { 
            IdentityUser user= await userManager.GetUserAsync(HttpContext.User);

            var context = new DataContext();
            PatientVaccine  patientVac = new PatientVaccine();
            patientVac = context.PatientVaccines.Find(int.Parse(id));
            patientVac.MedicalProfessionalsID = user.Id;


            context.PatientVaccines.Update(patientVac);
            context.SaveChanges();

            ViewBag.id = patientVac.PatientVaccineID;
            return RedirectToAction("Index");
        }

    }
}
