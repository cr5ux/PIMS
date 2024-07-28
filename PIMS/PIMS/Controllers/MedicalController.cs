using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Patient_IMS.Data;
using Patient_IMS.Models;
using PIMS.DTO;
using PIMS.Models;
using PIMS.Repository;
using System.IO;
using WebApplication4.DTO;

namespace Patient_IMS.Controllers
{
    public class MedicalController : Controller
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly IPasswordHasher<IdentityUser> passwordHasher;
        private readonly SignInManager<IdentityUser> signInManager;

        public MedicalController(SignInManager<IdentityUser> signInManager,UserManager<IdentityUser> userManger, IPasswordHasher<IdentityUser> passwordHasher, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManger;
            this.passwordHasher = passwordHasher;
            this.roleManager = roleManager;
            this.signInManager = signInManager;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            DataContext context = new DataContext();


            return View(context.MedicalProfessionals);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Search(string fullname)
        {

            DataContext context = new DataContext();
            var Med = context.MedicalProfessionals.Where(x => x.FullName.Contains(fullname));


            return View("Index",Med);

        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(string id)
        {
            DataContext context = new DataContext();
            var Med=context.MedicalProfessionals.Find(id);
            IdentityUser user = await userManager.FindByIdAsync(id);

            SignUp signup = new SignUp();



            signup.Speciality = Med.Speciality;
            signup.Phone = Med.PhoneNumber;
            signup.FullName = Med.FullName;
            signup.Email = user.Email;
            signup.DOB = Med.DateofBirth.ToString();
            signup.YearsOfExperience = Med.YearsOfExperience;
            signup.Gender = Med.Gender;
            System.Diagnostics.Debug.WriteLine(signup.Gender+"  Gender");
            signup.UserName = user.UserName;
            signup.Id = id;


            var l = context.DoctorShift.Where(x => string.Equals(x.MedicalProfessionalsID, id)).Select(x => x.ShiftID).FirstOrDefault();
            signup.ShiftID = l.ToString();


            var t= await userManager.GetRolesAsync(user);
            IdentityRole role = await roleManager.FindByNameAsync(t.FirstOrDefault());
            signup.MedID = role.Id.ToString();
               

            return View(signup);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(SignUp signUP)
        {
            DataContext context = new DataContext();

            var Med = context.MedicalProfessionals.Find(signUP.Id);
            IdentityUser user = await userManager.FindByIdAsync(signUP.Id);

            Med.FullName = signUP.FullName;
            Med.PhoneNumber = signUP.Phone;
            Med.Email = signUP.Email;
            Med.Speciality = signUP.Speciality;
            Med.Gender = signUP.Gender;
            Med.YearsOfExperience = signUP.YearsOfExperience;



            Med.Id = signUP.Id;

            DoctorShift DS = new DoctorShift();
            DS = context.DoctorShift.Where(x => x.MedicalProfessionalsID == signUP.Id).FirstOrDefault();

            DS.ShiftID = int.Parse(signUP.ShiftID);
            context.DoctorShift.Update(DS);
           

            user = Med;

            userManager.UpdateAsync(user);

            context.SaveChanges();

            return RedirectToAction("Index");
        }


        [Authorize(Roles ="Admin")]
        [HttpGet]
        public IActionResult SignUp()
        {
       
            ViewBag.MedProf = roleManager.Roles;


            return View();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Register(SignUp signUp)
        {
            DataContext context = new DataContext();
            if (ModelState.IsValid)
            {
                var user = new MedicalProfessionals();
                user.FullName = signUp.FullName;
                user.Email = signUp.Email;
                user.DateofBirth = DateOnly.Parse(signUp.DOB);
                user.PhoneNumber = signUp.Phone;
                user.UserName=signUp.UserName;
                user.YearsOfExperience= signUp.YearsOfExperience;
                user.Speciality=signUp.Speciality;
                user.Gender=signUp.Gender;
                user.RegistrationDate = DateTime.Now;

                //user.MedicalProfessionId = int.Parse(signUp.MedID);

                IdentityRole role = await roleManager.FindByIdAsync(signUp.MedID);
                IdentityResult result = await userManager.CreateAsync(user, signUp.Password);

             

                if (result.Succeeded)
                {
                    DoctorShift DS = new DoctorShift();
                    DS.AssignDate = DateOnly.Parse(DateTime.Now.Date.ToString());
                    DS.ShiftID = int.Parse(signUp.ShiftID);

                    var t=await userManager.FindByNameAsync(signUp.UserName);
                    DS.MedicalProfessionalsID= t.Id;

                    context.DoctorShift.Add(DS);
                    context.SaveChanges();


                    await userManager.AddToRoleAsync(user, role.Name);
                    return RedirectToAction("Index");
                }
                else
                {
                    foreach (IdentityError error in result.Errors)
                    {
                        ModelState.AddModelError("Error Message", error.Description);
                    }
                }

            }
          
            return View("SignUp");

        }


        [HttpGet]
        [AllowAnonymous]
        public IActionResult SignIn()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SignIn(SignIn signIn)
        {
            var context = new DataContext();
            if (ModelState.IsValid)
            {
                var result = await signInManager.PasswordSignInAsync(signIn.Username, signIn.Password, false, false);

                if (result.IsLockedOut)
                {
                    ModelState.AddModelError("", "Your account is Locked out. Kindly Wait");
                }
                else if (result.Succeeded)
                {
                    var user = (from l in context.MedicalProfessionals
                               where l.UserName == signIn.Username
                               select l).FirstOrDefault();

                    TempData["FullName"] = user.FullName;

                    IList<string> role = await userManager.GetRolesAsync(user);

                    System.Diagnostics.Debug.WriteLine(role[0]);
                    TempData["Role"] = role[0].ToString();

                    return RedirectToAction("Index","Home");
                 
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid Credential");
                }
            }

            return View();
        }


        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            IdentityUser user = await userManager.GetUserAsync(HttpContext.User);

            SignUp signUp = new SignUp();

            signUp.UserName = user.UserName;
            return View(signUp);
        }
        [HttpPost]
        public async Task<IActionResult> EditProfile(SignUp signUp)
        {
            IdentityUser user = await userManager.GetUserAsync(HttpContext.User);

            if (signUp.Password.ToString().Equals(signUp.ConfirmPassword.ToString()))
            {
                user.UserName = signUp.UserName;
                user.PasswordHash = signUp.Password;

                userManager.UpdateAsync(user);

                return RedirectToAction("Index", "Home");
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






















