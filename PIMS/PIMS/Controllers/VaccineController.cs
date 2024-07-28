                    using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Patient_IMS.Data;
using Patient_IMS.Models;
using PIMS.Repository;
 
namespace Patient_IMS.Controllers
{
    public class VaccineController : Controller
    {

        [HttpGet]
        public IActionResult Index()
        {
            var context = new DataContext();
            return View(context.Vaccines);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Register(Vaccine V)
        {
           
            var context = new DataContext();
            Vaccine vaccine = new Vaccine();
            vaccine.VaccineName = V.VaccineName;
            vaccine.VaccineDescription = V.VaccineDescription;
            vaccine.RegistrationDate = DateTime.Now;
            vaccine.IsActive = true;
            vaccine.Count=V.Count;

            context.Vaccines.Add(vaccine);
            context.SaveChanges();

            return View(vaccine);
        }



        [HttpPost]
        public IActionResult search(string name)
        {
            PatientVaccineRepository patientRepository = new PatientVaccineRepository();


            return View("Index", patientRepository.VaccineFromName(name));

        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Deactive(string id)
        {

            var vaccine = new Vaccine();

            var context = new DataContext();

            vaccine = context.Vaccines.Find(int.Parse(id));
            vaccine.IsActive = false;
            vaccine.Count = 0;

            context.Vaccines.Update(vaccine);
            context.SaveChanges();
            

            return RedirectToAction("Index");

        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult active(string id, int count)
        {

            var vaccine = new Vaccine();

            var context = new DataContext();

            vaccine = context.Vaccines.Find(int.Parse(id));
            vaccine.IsActive = true;
            vaccine.Count= count;

            context.Vaccines.Update(vaccine);
            context.SaveChanges();




            return RedirectToAction("Index");

        }

    }
}
