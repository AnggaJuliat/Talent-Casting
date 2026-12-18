using Microsoft.AspNetCore.Mvc;

namespace TalentCasting.Controllers
{
    public class BackupDataTalentController : Controller
    {
        public IActionResult PosterEvent()
        {
            return View();
        }
        public IActionResult PhotoTalent()
        {
            return View();
        }
        public IActionResult VideoTalent()
        {
            return View();
        }
    }
}
