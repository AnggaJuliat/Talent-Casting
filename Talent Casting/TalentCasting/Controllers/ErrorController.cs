using Microsoft.AspNetCore.Mvc;

namespace TalentCasting.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Unauthorized()
        {
            return View();
        }
    }
}
