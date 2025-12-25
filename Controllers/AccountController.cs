using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using Pasla.Models;

namespace Pasla.Controllers
{
    public class AccountController : Controller
    {
        private PaslaDBEntities db = new PaslaDBEntities();

        // GET: Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.PasswordHash == password);
            if (user != null)
            {
                FormsAuthentication.SetAuthCookie(user.Email, false);
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Invalid email or password.");
            return View();
        }

        // GET: Account/Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(string name, string email, string password, string role)
        {
            if (db.Users.Any(u => u.Email == email))
            {
                ModelState.AddModelError("", "Email already exists.");
                return View();
            }

            var newUser = new User
            {
                Name = name,
                Email = email,
                PasswordHash = password, // In production, hash this!
                Role = string.IsNullOrEmpty(role) ? "user" : role, // Default to user
                RegistrationDate = DateTime.Now
            };

            db.Users.Add(newUser);
            db.SaveChanges();

            // Auto login after register
            FormsAuthentication.SetAuthCookie(newUser.Email, false);
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/Logout
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/Profile
        [Authorize]
        public ActionResult Profile()
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.Include("Tickets").Include("Tickets.Event").FirstOrDefault(u => u.Email == userEmail);
            return View(user);
        }
    }
}
