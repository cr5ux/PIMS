using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Patient_IMS.Data;
using Patient_IMS.Models;
using PIMS.Models;
using PIMS.Repository;
using System.Data;
using static System.Net.Mime.MediaTypeNames;

namespace Patient_IMS.Controllers
{
    public class TestResultController : Controller
    {
		private RoleManager<IdentityRole> roleManager { get; set; }
		private UserManager<IdentityUser> userManager { get; set; }
        private readonly IWebHostEnvironment webHostEnvironment;

        public TestResultController(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager, IWebHostEnvironment webHostEnvironment)
		{
			this.roleManager = roleManager;
			this.userManager = userManager;
            this.webHostEnvironment = webHostEnvironment;
		}

		public async Task<IActionResult> Index()
        {
            var context = new DataContext();
            IdentityUser user = await userManager.GetUserAsync(HttpContext.User);

            IList<string> role = await userManager.GetRolesAsync(user);
  
            
            string RoleName= role[0].ToString().Substring(0,5);


      
            TestResultRepository repository = new TestResultRepository();
            var ListT = repository.TestForWhichDiagnosis(RoleName);

          


            return View(ListT);
        }




        [Authorize (Roles ="Receptionist")]
        public IActionResult TestsOrdered()
        {
            return View();
        }




        [Authorize (Roles ="Doctor")]
        [HttpGet]
        public IActionResult AddDiagnosisTest(int DID)
        {
            TestRepositorycs test = new TestRepositorycs();
           
            ViewBag.DID = DID;
            return View(test.Tests());
        }

        [HttpPost]
        public IActionResult Register(string []tests, string DiagnosisID)
        {
            var context = new DataContext();
           
      
           
            foreach (var test in tests)
            {
				TestResult result = new TestResult();
				result.Date = DateOnly.FromDateTime(DateTime.Now);
                result.Time = TimeOnly.FromDateTime(DateTime.Now);
                result.DiagnosisID = int.Parse(DiagnosisID);
                result.TestID = int.Parse(test);

                context.TestResults.Add(result);
                context.SaveChanges();

            }
            return RedirectToAction("Index", "Diagnosis");
            
    
           
        }
        public IActionResult Reg(string DID)
        {

            var context = new DataContext();
            TestResult result = new TestResult();

            result.Date = DateOnly.FromDateTime(DateTime.Now);
            result.Time = TimeOnly.FromDateTime(DateTime.Now);
            result.DiagnosisID = int.Parse(DID);
            result.TestID = 1;

            context.TestResults.Add(result);
            context.SaveChanges();

            return RedirectToAction("Medication", routeValues: new {DID=DID});
        }





        [Authorize (Roles ="Doctor")]
        [HttpGet]
        public IActionResult Medication(string DID)
        {
            ViewBag.DID = DID;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Medication(string Medication,string DiagnosisID, string? FollowUp)
        {
            IdentityUser user = await userManager.GetUserAsync(HttpContext.User);

            var context = new DataContext();
            

            var res = from tr in context.TestResults
                      where tr.DiagnosisID == int.Parse(DiagnosisID)
                      select new {tr.Date,tr.DiagnosisID,tr.Time,tr.TestResultID,tr.TestID,tr.MedicalProfessionalsID};

            foreach (var tr in res)
            {
                TestResult result = new TestResult();
                result.Date =tr.Date;
                result.TestID = tr.TestID;
                result.TestResultID=tr.TestResultID;
                result.Time=tr.Time;
                result.DiagnosisID=tr.DiagnosisID;
                result.MedicationDescription = Medication;
                result.MedicalProfessionalsID = tr.MedicalProfessionalsID;

                context.TestResults.Update(result);
                context.SaveChanges();
            }
           

             if(FollowUp !=null)
            {
                var Diag = from v in context.Vitals
                           join Vis in context.Visitations
                           on v.VisitationID equals Vis.VisitationID
                           join p in context.Patients
                           on Vis.PatientID equals p.PatientID
                           where v.DiagnosisID == int.Parse(DiagnosisID)
                           select new { ID = p.PatientID, Name = p.FullName };


                var Fu = DateTime.Parse(FollowUp);
                Visitation visitation = new Visitation();

                visitation.Date = DateOnly.FromDateTime(Fu);
                visitation.Time = TimeOnly.FromDateTime(Fu);
                visitation.VisitDescription = "Follow Up appointment";
                visitation.IsScheduled = true;
                visitation.MedicalProfessionalsID = user.Id;
                foreach (var u in Diag)
                {
                    visitation.PatientID = u.ID;
                }


                context.Visitations.Add(visitation);
                context.SaveChanges();

            }






            return RedirectToAction("Index","Diagnosis");
          
        }



        [Authorize(Roles = "Laboratorist, Radiologist")]
        [HttpGet]
        public IActionResult UploadResult(string id)
        {
            ViewBag.TRID=id;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UploadResult(string TestResultID, IFormFile Result)
        {

            IdentityUser user = await userManager.GetUserAsync(HttpContext.User);
            var context = new DataContext();

            var T = context.TestResults.Find(int.Parse(TestResultID));


            TestResult TR = new TestResult();
            TR=context.TestResults.Find(int.Parse(TestResultID));

      
            string imgpath = "TestResults/" + Guid.NewGuid().ToString() + Path.GetExtension(Result.FileName);
            string serverPath = Path.Combine(webHostEnvironment.WebRootPath, imgpath);
            Result.CopyTo(new FileStream(serverPath, FileMode.Create));

            TR.ResultPath= imgpath;
            TR.MedicalProfessionalsID = user.Id;


            context.Update(TR);
            context.SaveChanges();

			

            if(T.ResultPath == null)
            {
                TestResultRepository testResultRepository = new TestResultRepository();
                var pt = testResultRepository.PatientIDFromTRID(int.Parse(TestResultID));


                Message Mess = new Message();
                Mess.MessageDescription = "Your Result is Ready";
                Mess.Datetime = DateTime.Now;
                Mess.MedicalProfessionalsID = user.Id;
                Mess.PatientID = pt;

                context.Message.Add(Mess);
                context.SaveChanges();
            }
            else
            {
                TestResultRepository testResultRepository = new TestResultRepository();
                var pt = testResultRepository.PatientIDFromTRID(int.Parse(TestResultID));


                Message Mess = new Message();
                Mess.MessageDescription = "Your Result has been Changed";
                Mess.Datetime = DateTime.Now;
                Mess.MedicalProfessionalsID = user.Id;
                Mess.PatientID = pt;

                context.Message.Add(Mess);
                context.SaveChanges();
            }



			return RedirectToAction("Index");

        }



        [Authorize (Roles ="Doctor")]  
        [HttpGet]
        public async Task<IActionResult> CheckResult(string id)
        {

           

            TestResultRepository repository = new TestResultRepository();
            var M = repository.MedicationD(int.Parse(id));

            

            return View(M);
        }


        [Authorize(Roles = "Doctor")]
        [HttpGet]
        public async Task<IActionResult> PatientResults()
        {
            IdentityUser user = await userManager.GetUserAsync(HttpContext.User);

            TestResultRepository repository = new TestResultRepository();
            
            return View(repository.ResultOfPatient(user.Id));
        }


        

    }
}
