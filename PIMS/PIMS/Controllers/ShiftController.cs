using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Patient_IMS.Data;
using Patient_IMS.Models;
using PIMS.DTO;
using PIMS.Models;
using PIMS.Repository;

namespace PIMS.Controllers
{
    public class ShiftController : Controller
    {

        [HttpGet]
        public IActionResult Index()
        {
            var context = new DataContext();
            return View(context.Shift);
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Register(ShiftInfo shift)
        {
            var context = new DataContext();

            Shift s = new Shift();

                s.ShiftDescription = shift.ShiftDescription;
                s.ShiftName = shift.ShiftName;

            context.Shift.Add(s);
            context.SaveChanges();

            for (int Sg =0; Sg<shift.DayOfWeek.Count(); Sg++)
            {
                ShiftDetails shiftDetails = new ShiftDetails();
                    shiftDetails.DateOfTheWeek = shift.DayOfWeek[Sg];
                if(shift.StartingTime[Sg] >= shift.EndingTime[Sg])
                {
                    ModelState.AddModelError("Error Message", "Invalid Starting Time");
                    return View();
                    
                }
                else
                {
                    shiftDetails.StartingTime = shift.StartingTime[Sg];
                    shiftDetails.EndingTime = shift.EndingTime[Sg];
                }
                   

               
                var f = context.Shift.Max(x => s.ShiftID);
                shiftDetails.ShiftID = f;
                context.ShiftDetail.Add(shiftDetails);
                context.SaveChanges();
            }


            return RedirectToAction("Index");
        }



     


    }
}
