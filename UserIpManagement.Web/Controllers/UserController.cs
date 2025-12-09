using Microsoft.AspNetCore.Mvc;

namespace UserIpManagement.MVC.Controllers
{
    public class UserController : Controller
    {
        
        // DISPLAY LISTING PAGE
        // JS loads all users using GET /api/User/all
        
        public IActionResult Index()
        {
            return View();
        }

        
        // DISPLAY CREATE USER PAGE
        // JS handles user creation + IP assignment
        
        public IActionResult Create()
        {
            return View();
        }

        
        // DISPLAY EDIT PAGE
        // JS loads user with GET /api/User/{userId}
        
        public IActionResult Edit(int userId)
        {
            if (userId <= 0)
                return RedirectToAction("Index");

            ViewBag.UserId = userId;
            return View();
        }

        
        // OPTIONAL: DETAILS PAGE
        // Not required but ready for future extension
        
        public IActionResult Details(int userId)
        {
            if (userId <= 0)
                return RedirectToAction("Index");

            ViewBag.UserId = userId;
            return View();
        }

        
        // DELETE CONFIRMATION PAGE
        // JS does DELETE /api/User/delete/{userId}
        
        public IActionResult Delete(int userId)
        {
            if (userId <= 0)
                return RedirectToAction("Index");

            ViewBag.UserId = userId;
            return View();
        }
    }
}
