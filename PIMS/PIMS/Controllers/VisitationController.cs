using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Patient_IMS.Data;
using Patient_IMS.Models;
using PIMS.DTO;
using PIMS.Repository;

namespace PIMS.Controllers
{
    public class VisitationController : Controller
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly IPasswordHasher<IdentityUser> passwordHasher;

        public VisitationController(UserManager<IdentityUser> userManger, IPasswordHasher<IdentityUser> passwordHasher, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManger;
            this.passwordHasher = passwordHasher;
            this.roleManager = roleManager;
        }

        public IActionResult Index()
        {
           VisitationRepository visitationRepository = new VisitationRepository();


            return View(visitationRepository.PatientsVisitation());
        }




        [Authorize (Roles = "Receptionist")]
        [HttpGet]
        public IActionResult Register(string id)
        {
            ViewBag.Id = id;

            return View();
        }
        [HttpPost]
        public IActionResult Add()
        {
            DataContext context = new DataContext();

            Visitation visit = new Visitation();
           
            ShiftRepository shiftRepository = new ShiftRepository();

           int t = shiftRepository.returnNumberOfPatients(Request.Form["MedicalProfessionalsID"],DateTime.Now);
            int count = context.Visitations.Where(x => x.MedicalProfessionalsID == Request.Form["MedicalProfessionalsID"].ToString() && x.Date==DateOnly.FromDateTime(DateTime.Now)).Count();

            if (t<0)
            {
                ModelState.AddModelError("Error messsage", "Invalid Date");
            }
            else if (count >= t)
            {
                ModelState.AddModelError("Error messsage", "Full Capacity has been Reach Try another date");

            }
            else 
            {
                visit.Date = DateOnly.FromDateTime(DateTime.Now);
                visit.Time = TimeOnly.FromDateTime(DateTime.Now);
                visit.VisitDescription = Request.Form["VisitDescription"];
                visit.IsScheduled = false;
                visit.MedicalProfessionalsID = Request.Form["MedicalProfessionalsID"];
                visit.PatientID = int.Parse(Request.Form["PatientID"]);



                context.Visitations.Add(visit);
                context.SaveChanges();
            }
           
        

            return RedirectToAction("Index");
        }


        [Authorize(Roles = "Receptionist")]
        [HttpGet]
        public IActionResult  Edit(string id)
        {
            VisitationRepository visitationRepository = new VisitationRepository();

            return View(visitationRepository.VisitationsFromID(int.Parse(id)));
        }
        [HttpPost]
        public IActionResult Update(Visitation v)
        {
            DataContext context = new DataContext();

            Visitation visit = new Visitation();

            visit.VisitationID = v.VisitationID;
            visit.Date = DateOnly.FromDateTime(DateTime.Now);
            visit.Time = TimeOnly.FromDateTime(DateTime.Now);
            visit.VisitDescription =v.VisitDescription;
            visit.IsScheduled = false;
            visit.MedicalProfessionalsID = v.MedicalProfessionalsID;
            visit.PatientID = v.PatientID;


            context.Visitations.Update(visit);
            context.SaveChanges();

            return RedirectToAction("Index");
        }




        [HttpGet]
        public IActionResult Schedule()
        {
 
            return View();
        }
        [HttpPost]
        public IActionResult Schedule(PatientSchedule PS)
        {
           
            DataContext context = new DataContext();

            ShiftRepository shiftRepository = new ShiftRepository();


            var t = shiftRepository.returnNumberOfPatients(Request.Form["MedID"]);

            if(t<0)
            {
                ModelState.AddModelError("Error messsage", "Invalid Date");
                
            }
            else if (context.Visitations.Where(x => x.MedicalProfessionalsID == PS.MedicalProfessionalsID).Count() >= t)
            {
                ModelState.AddModelError("Error messsage", "Full Capacity has been Reach Try another date");
                
            }
            else
            {
                
                var Fu = DateTime.Parse(PS.Date);
                Visitation visitation = new Visitation();


                visitation.Date = DateOnly.FromDateTime(Fu);
                visitation.Time = TimeOnly.FromDateTime(Fu);
                visitation.VisitDescription = PS.VisitDescription;
                visitation.IsScheduled = true;
                visitation.MedicalProfessionalsID = PS.MedicalProfessionalsID;

                visitation.PatientID = int.Parse(TempData["PatientID"].ToString());
                TempData.Keep("PatientID");



                context.Visitations.Add(visitation);
                context.SaveChanges();

                return RedirectToAction("EditScheduleIndex");
            }

            return View();
        }



        [HttpGet]
        public IActionResult EditScheduleIndex()
        {
            VisitationRepository visitationRepository = new VisitationRepository();
            var t = int.Parse(TempData["PatientID"].ToString());
            var l = visitationRepository.PatientSchedule(t);

            TempData.Keep("PatientID");
            return View(l);
        }
    
        [HttpGet]
        public IActionResult EditSchedule(string VisitationID)
        {
            VisitationRepository visitationRepository = new VisitationRepository();
          
            return View(visitationRepository.VisitationsFromID(int.Parse(VisitationID)));
        }
        [HttpPost]
        public IActionResult EditSchedule(PatientSchedule PS)
        {
            var context = new DataContext();
			Visitation Vis = new Visitation();
			Vis = context.Visitations.Find(PS.VisitationID);

			Vis.VisitDescription = PS.VisitDescription;
			Vis.Date = DateOnly.FromDateTime(DateTime.Parse(PS.Date));
			Vis.Time = TimeOnly.FromDateTime(DateTime.Parse(PS.Date));
			Vis.MedicalProfessionalsID = PS.MedicalProfessionalsID;

			context.Update(Vis);
			context.SaveChanges();
			return View();
        }



        [HttpPost]
        public IActionResult search(string id)
        {
            ShiftRepository shiftRepository = new ShiftRepository();


            return View("Schedule", shiftRepository.ShiftInformation(id));

        }

        [HttpPost]
        public IActionResult filter(string speciality)
        {
            MedicalProfessionalRepository med = new MedicalProfessionalRepository();
            ViewBag.spec = med.MedProfessionalSpeciality(speciality);

            return View("Schedule");

        }
        [HttpPost]
        public IActionResult filterVis(string speciality)
        {
            MedicalProfessionalRepository med = new MedicalProfessionalRepository();
            ViewBag.spec = med.MedProfessionalSpeciality(speciality);

            return View("Register");

        }

            [HttpPost]
        public IActionResult searchVis(string id)
        {
            ShiftRepository shiftRepository = new ShiftRepository();

            ViewBag.Id = (Request.Form["PatientID"]);

            return View("Register", shiftRepository.ShiftInformation(id));

        }




    }
}
