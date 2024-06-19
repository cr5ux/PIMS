using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Patient_IMS.Data;
using Patient_IMS.Models;
using PIMS.Models;

namespace PIMS.Controllers
{
    public class MessageController : Controller
    {
        private RoleManager<IdentityRole> roleManager { get; set; }
        private UserManager<IdentityUser> userManager { get; set; }

        public MessageController(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
        }

        public IActionResult Index()
        {
            var context = new DataContext();

            return View(context.Patients);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Add(string id)
        {
            var context = new DataContext();

            return View(context.Patients.Find(int.Parse(id)));
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddToAll(string Message)
        {
            var context = new DataContext();
            IdentityUser user = await userManager.GetUserAsync(HttpContext.User);

            foreach(var item in context.Patients)
            {
                Message Mess = new Message();
                Mess.MessageDescription = Message;
                Mess.Datetime = DateTime.Now;
                Mess.MedicalProfessionalsID = user.Id;
                Mess.PatientID = item.PatientID;

                context.Message.Add(Mess);
                context.SaveChanges();

            }

            return View("Index");
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Register(Message M)
        {
            var context = new DataContext();
            IdentityUser user = await userManager.GetUserAsync(HttpContext.User);

            Message Mess= new Message();
            Mess.MessageDescription= M.MessageDescription;
            Mess.Datetime = DateTime.Now;
            Mess.MedicalProfessionalsID = user.Id;
            Mess.PatientID= M.PatientID;

            context.Message.Add(Mess);
            context.SaveChanges();

            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult ViewMessages(string id)
        {
            var context = new DataContext();
            
            return View(context.Message.Where(x => x.PatientID == int.Parse(id) && x.Datetime >= DateTime.Now.AddDays(-3)));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult ViewAllMessage(string id)
        {
            var context = new DataContext();

            return View("viewMessages",context.Message.Where(x => x.PatientID == int.Parse(id)));
        }




        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult MultipleUserMessage()
        {
            var context = new DataContext();

            return View(context.Patients);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> MultipleUserMessage(int[] PatientID, string message)
        {
            var context = new DataContext();
            IdentityUser user = await userManager.GetUserAsync(HttpContext.User);

        

            foreach (var item in PatientID)
            {
                Message Mess = new Message();
                Mess.MessageDescription = message;
                Mess.Datetime = DateTime.Now;
                Mess.MedicalProfessionalsID = user.Id;
                Mess.PatientID = item;

                context.Message.Add(Mess);
                context.SaveChanges();

            }

            return RedirectToAction("Index");

           
        }






        [HttpGet]
        public IActionResult PatientViewMessage(string id)
        {
            var context = new DataContext();

            return View(context.Message.Where(x => x.PatientID == int.Parse(id) && x.Datetime >= DateTime.Now.AddDays(-3)));
        }


        [HttpGet]
        public IActionResult PatientViewAllMessages(string id)
        {
            var context = new DataContext();

            return View("PatientViewMessage", context.Message.Where(x => x.PatientID == int.Parse(id)));
        }





    }
}
