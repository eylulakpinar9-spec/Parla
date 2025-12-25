using System;
using System.Linq;
using System.Web.Mvc;
using Pasla.Models; // Assuming your EF model namespace

namespace Pasla.Controllers
{
    public class HomeController : Controller
    {
        private PaslaDBEntities db = new PaslaDBEntities(); // EF Context

        public ActionResult Index(string search)
        {
            // Statistics for Dashboard
            ViewBag.TotalUsers = db.Users.Count();
            ViewBag.ActiveTickets = db.Tickets.Count(t => t.Status == "Active");
            ViewBag.EventsCount = db.Events.Count();

            // Event List
            var events = db.Events.AsQueryable();

            if (User.Identity.IsAuthenticated)
            {
                var email = User.Identity.Name;
                var user = db.Users.FirstOrDefault(u => u.Email == email);
                if (user != null && user.Role == "organizer")
                {
                    ViewBag.IsOrganizer = true;
                }
            }

            if (!string.IsNullOrEmpty(search))
            {
                events = events.Where(e => e.Title.Contains(search));
            }

            return View(events.OrderByDescending(e => e.EventDate).ToList());
        }

        public ActionResult About()
        {
            return View();
        }
    }
}
