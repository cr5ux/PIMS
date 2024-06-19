using Microsoft.AspNetCore.Mvc;
using Patient_IMS.Models;
using PIMS.DTO;
using PIMS.Repository;
using System.Diagnostics;

namespace Patient_IMS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            HomeRepository homeRepository = new HomeRepository();

            return View(await homeRepository.BasicInformation());
        }
        public async Task<IActionResult> HomePatient()
        {
            var t = int.Parse(TempData["PatientID"].ToString());
            TempData.Keep("PatientID");

            HomeRepository homeRepository = new HomeRepository();

            return View(await homeRepository.BasicpatientInformation(t));
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult AccessDenied()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}