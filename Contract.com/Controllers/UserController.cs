using DataAccessLayer.IRepository;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace Contract.com.Controllers
{
    public class UserController : Controller
    {
        private readonly IRepos _irepo;
        public UserController (IRepos irepo)
        {
            _irepo = irepo;
        }

        [HttpGet]
        public IActionResult RegisterUser()
        {
            return View();
        }
        [HttpPost]
        public IActionResult RegisterUser(User_Details data)
        {
            if (ModelState.IsValid)
            {
                _irepo.RegiserUser(data);
                return RedirectToAction("AuthenticateUser");
            }
            return View(data);
        }

        [HttpGet]
        public IActionResult AuthenticateUser()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AuthenticateUser(string uEmail, string uPassword)
        {
            var res = _irepo.ValidateUser(uEmail, uPassword);
            if (res == true)
            {
                return RedirectToAction("ListAllEmployee","Employee");
            }
            ViewData["error"] = "Invalid User";
            return View();
        }

        [HttpGet]
        public IActionResult UpdateProfile(string EmailId)
        {
            var res = _irepo.GetUser(EmailId);
            return View(res);
        }
        [HttpPost]
        public IActionResult UpdateProfile(User_Details data)
        {
            if (ModelState.IsValid)
            {
                var res = _irepo.UpdateUser(data);
                return RedirectToAction("ListAllEmployee","Employee");
            }
            return View(data);
        }
    }
}
