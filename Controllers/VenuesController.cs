using System;
using System.Linq;
using System.Web.Mvc;
using Pasla.Models;

namespace Pasla.Controllers
{
    public class VenuesController : Controller
    {
        private PaslaDBEntities db = new PaslaDBEntities();

        // GET: Venues/Create
        [Authorize]
        public ActionResult Create()
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || user.Role != "organizer")
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // POST: Venues/Create
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Venue venue)
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || user.Role != "organizer")
            {
                return RedirectToAction("Index", "Home");
            }

            if (ModelState.IsValid)
            {
                venue.CreatedAt = DateTime.Now;
                venue.LastModifiedAt = DateTime.Now;

                db.Venues.Add(venue);
                db.SaveChanges();
                return RedirectToAction("Create", "Events"); // Redirect to Create Event after venue
            }

            return View(venue);
        }
    }
}
