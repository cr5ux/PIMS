using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Patient_IMS.Data;
using Patient_IMS.Models;
using PIMS.DTO;
using PIMS.Repository;
using System.Collections.Concurrent;
using System.Data;
using System.Globalization;

namespace Patient_IMS.Controllers
{
    public class PatientController : Controller
    {
        
        public IActionResult Index()
        {
            PatientRepository patientRepository = new PatientRepository();
          
            return View(patientRepository.AllPatients());
        }


        [Authorize(Roles = "Receptionist")]
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Patient p) {

            Patient patient = new Patient();

            DataContext dataContext = new DataContext();
            if (p.Password.ToString().Equals(Request.Form["ConfirmPassword"].ToString()))
            {
                patient.FullName = p.FullName;
                patient.PhoneNumber = p.PhoneNumber;
                patient.EmergencyContact = p.EmergencyContact;
                patient.Email = p.Email;
                patient.Username = p.Username;
                patient.DateofBirth = p.DateofBirth;
                patient.Password = p.Password;
                patient.Address = p.Address;
                patient.RegistrationDate= DateTime.Now;
                patient.Gender = p.Gender;


                dataContext.Patients.Add(patient);
                dataContext.SaveChanges();
            }
            else
            {
                ModelState.AddModelError("ErrorMessage", "Passwords Don't match");
                return View("Add");
            }
         
           
            return View(patient);
         
        }

        [Authorize(Roles = "Receptionist")]
        [HttpGet]
        public ActionResult Edit(string id)
        {
            var context = new DataContext();
            Patient patient = new Patient();

            patient= context.Patients.Find(int.Parse(id));

            context.SaveChanges();

            return View(patient);
        }
        [HttpPost]
        public IActionResult Edit(Patient patient)
        {
            var context = new DataContext();
            context.Patients.Update(patient);
            context.SaveChanges();

            return RedirectToAction("Index");

        }


        [HttpGet]
        public IActionResult PatientSignIn()
        {

            return View();
        }
        [HttpPost]
        public IActionResult PatientSignIn(PatientSignIn patientSignIn)
        {
            var context = new DataContext();
            PatientSignIn p = new PatientSignIn();

            var patient = (from Pat in context.Patients
                          where Pat.Password == patientSignIn.Password && Pat.Username == patientSignIn.Username
                          select new { Pat.FullName, Pat.PatientID }).FirstOrDefault();

            if(patient != null )
            {
                TempData["PatientID"]=patient.PatientID;
                TempData.Keep("PatientID");
                TempData["PatientName"] = patient.FullName;

                return RedirectToAction("HomePatient", "Home");
            }
            else if(patient == null)
            {
                   ModelState.AddModelError("ErrorMessage", "Invalid Credentials");
                    
            }
            return View();

        }

        [HttpPost]
        //[Authorize(Roles = "Receptionist")]
        public IActionResult search(string FullName)
        {
            PatientRepository patientRepository = new PatientRepository();
        

            return View("Index", patientRepository.patientFromUsername(FullName));

        }

        [HttpGet]
        public IActionResult Medical(string id)
        {
            ViewBag.id = id;



            return View();
        }


        [HttpGet]
        public IActionResult EditProfile()
        {
            var context = new DataContext();
            var id = TempData["PatientID"];

            TempData.Keep("PatientID");

            return View(context.Patients.Find(id));
        }
        [HttpPost]
        public IActionResult EditProfile(Patient P)
        {
            var context= new DataContext();
            var id = TempData["PatientID"];

            TempData.Keep("PatientID");

            var pat = context.Patients.Find(id);
            pat.Username= P.Username;

            if(P.Password.ToString().Equals(Request.Form["ConfirmPassword"].ToString()))
            {
                pat.Password = P.Password;
                context.Patients.Update(pat);
                context.SaveChanges();

                return RedirectToAction("HomePatient","Home");
            }
            else
            {
                ModelState.AddModelError("ErrorMessage", "Passwords Don't match");
                
            }
           

            return View();
        }

        [HttpGet]

        public IActionResult Forgotpassword()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Forgotpassword(string newPassword, string confirmPassword, string Random)
        {
            return View();
        }

    }
}

