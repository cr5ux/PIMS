using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Patient_IMS.Data;
using Patient_IMS.Models;

namespace Patient_IMS.Controllers
{
    public class MedicalHistoryController : Controller
    {

        private readonly UserManager<IdentityUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly IPasswordHasher<IdentityUser> passwordHasher;

        public MedicalHistoryController(UserManager<IdentityUser> userManger, IPasswordHasher<IdentityUser> passwordHasher, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManger;
            this.passwordHasher = passwordHasher;
            this.roleManager = roleManager;
        }


        [HttpGet]
        public async Task<IActionResult> Index(Patient p)
        {
    

            return View(p);
        }
        [HttpPost]
        public IActionResult Register(string medID)
        {
            MedicalHistory MH = new MedicalHistory();
            var context = new DataContext();

            var id= context.Patients.Max(i => i.PatientID); 
          
            MH.question1= Request.Form["question1"];
            MH.question2 = Request.Form["question2"];
            MH.PatientID= id;
            


            context.MedicalHistory.Add(MH);
            context.SaveChanges();



            return View();

        }

    }
}
