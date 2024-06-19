using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using WebApplication4.DTO;

namespace WebApplication4.Controllers
{
    public class RoleController : Controller
    {

        private RoleManager<IdentityRole> roleManager { get; set; }
        private UserManager<IdentityUser> userManager { get; set; }

        public RoleController(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            return View(roleManager.Roles);
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([Required] string name)
        {
            if (ModelState.IsValid)
            {
                if (!await roleManager.RoleExistsAsync(name))
                {
                    IdentityResult result = await roleManager.CreateAsync(new IdentityRole(name));
                    if (result.Succeeded)
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        foreach (IdentityError error in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }

                    }
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Role name" + name + "already in the IdentityRole Database");

            }
            return View();
            //}

            //[HttpGet]
            //public async Task<IActionResult> Update(string id)
            //{

            //    IdentityRole role = await roleManager.FindByIdAsync(id);
            //    List<IdentityUser> members = new List<IdentityUser>();
            //    List<IdentityUser> nonMembers = new List<IdentityUser>();
            //    foreach (IdentityUser user in userManager.Users.ToList())
            //    {
            //        var list = await userManager.IsInRoleAsync(user, role.Name) ?
            //            members : nonMembers;
            //        list.Add(user);
            //    }
            //    return View(new RoleEdit
            //    {
            //        Role = role,
            //        Members = members,
            //        NonMembers = nonMembers
            //    });


            //}
            //[HttpPost]
            //public async Task<IActionResult> Update(string roleId, string RoleName, string[] AddIds, string[] DeleteIds)//(RoleModification model)
            //{
            //    IdentityResult result;
            //    if (ModelState.IsValid)
            //    {
            //        foreach (string userId in AddIds ?? new string[] { })
            //        {
            //            IdentityUser user = await userManager.FindByIdAsync(userId);
            //            if (user != null)
            //            {
            //                result = await userManager.AddToRoleAsync(user, RoleName);
            //                if (!result.Succeeded)
            //                {
            //                    foreach (IdentityError error in result.Errors)
            //                    {
            //                        ModelState.AddModelError(string.Empty, error.Description);
            //                    }
            //                }
            //            }
            //        }
            //        foreach (string userId in DeleteIds ?? new string[] { })
            //        {
            //            IdentityUser user = await userManager.FindByIdAsync(userId);
            //            if (user != null)
            //            {
            //                result = await userManager.RemoveFromRoleAsync(user, RoleName);
            //                if (!result.Succeeded)
            //                {
            //                    foreach (IdentityError error in result.Errors)
            //                    {
            //                        ModelState.AddModelError(string.Empty, error.Description);
            //                    }
            //                }
            //            }
            //        }
            //    }

            //    if (ModelState.IsValid)
            //        return RedirectToAction("Index");
            //    else
            //        return await Update(roleId);
            //}

        }
    }
}
