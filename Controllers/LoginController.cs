using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace LMSystem.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public List<LoginModel> PutValue()
        {
            var users = new List<LoginModel>
            {
                new LoginModel
                {
                    id = 1,
                    username = "admin",
                    password = "12345"
                },
                new LoginModel
                {
                    id = 2,
                    username = "mycodingproject",
                    password = "myc546"
                },
                new LoginModel
                {
                    id = 3,
                    username = "my",
                    password = "myc"
                }
            };

            return users;
        }

        [HttpPost]
        public IActionResult Verify(LoginModel usr)
        {
            var users = PutValue();

            var user = users.FirstOrDefault(u =>
                u.username == usr.username &&
                u.password == usr.password);

            if (user != null)
            {
                TempData["message"] = "Login Success";
                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.message = "Login Failed";
            return View("Index");
        }

        public IActionResult Logout()
        {
            TempData["message"] = "Logged out successfully.";
            return RedirectToAction("Index");
        }
    }
}