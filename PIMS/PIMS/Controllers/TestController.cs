using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Patient_IMS.Data;
using Patient_IMS.Models;
using PIMS.Repository;
using System.Runtime.InteropServices;

namespace Patient_IMS.Controllers
{
    public class TestController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var context = new DataContext();
            return View(context.Test);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Register(Test T)
        {
            var context = new DataContext();

            Test test = new Test();
            test.TestName = T.TestName;
            test.TestDescription = T.TestDescription;
            test.RegistrationDate= DateTime.Now;
            test.IsActive = true;

            context.Test.Add(test);
            context.SaveChanges();
            return View(test);
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult search(string name)
        {
            TestRepositorycs patientRepository = new TestRepositorycs();


            return View("Index", patientRepository.TestFromName(name));

        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Deactive(string id)
        {

            var test= new Test();

            var context = new DataContext();

            test=context.Test.Find(int.Parse(id));
            test.IsActive=false;

            context.Test.Update(test);
            context.SaveChanges();
;

            return RedirectToAction("Index");

        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult active(string id)
        {

            var test = new Test();

            var context = new DataContext();

            test = context.Test.Find(int.Parse(id));
            test.IsActive = true;

            context.Test.Update(test);
            context.SaveChanges();




            return RedirectToAction("Index");

        }

    }
}
