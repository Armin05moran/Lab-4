using Microsoft.AspNetCore.Mvc;
using ArminMoranMVCApp.Models;

namespace ArminMoranMVCApp.Controllers
{
    public class UsersController : Controller
    {
        UsersContext uc = new();
        public IActionResult AMView()
        {
            return View(uc.Amtables.ToList());
        }
    }
}
