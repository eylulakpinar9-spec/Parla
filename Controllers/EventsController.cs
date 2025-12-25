using System;
using System.Linq;
using System.Web.Mvc;
using Pasla.Models;

namespace Pasla.Controllers
{
    public class EventsController : Controller
    {
        private PaslaDBEntities db = new PaslaDBEntities();

        // GET: Events/Details/5
        public ActionResult Details(int id)
        {
            Event evt = db.Events.Include("Venue").Include("Organizer").FirstOrDefault(e => e.EventID == id);
            if (evt == null)
            {
                return HttpNotFound();
            }
            return View(evt);
        }

        // GET: Events/Payment/5
        [Authorize] // Requires Login
        public ActionResult Payment(int id)
        {
            var evt = db.Events.Find(id);
            if (evt == null) return HttpNotFound();
            
            // Pass event to view for confirmation
            return View(evt);
        }

        // POST: Events/ConfirmPurchase
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmPurchase(int eventId)
        {
            var evt = db.Events.Find(eventId);
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (evt != null && user != null)
            {
                // Create Ticket
                var ticket = new Ticket
                {
                    EventID = evt.EventID,
                    UserID = user.UserID,
                    Code = "TKT-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                    Status = "Active",
                    LastModifiedAt = DateTime.Now
                };
                db.Tickets.Add(ticket);
                db.SaveChanges(); // Save to get TicketID

                // Log Payment
                var payment = new Payment
                {
                    TicketID = ticket.TicketID,
                    UserID = user.UserID,
                    Amount = evt.Price, 
                    PaymentDate = DateTime.Now
                };
                db.Payments.Add(payment);

                // Send Notification
                var notif = new Notification
                {
                    UserID = user.UserID,
                    Message = "Successfully purchased ticket for " + evt.Title,
                    NotificationDate = DateTime.Now,
                    IsRead = false
                };
                db.Notifications.Add(notif);

                // Update SoldTicketCount (Trigger handles this but we can also do it here if trigger not relied on, 
                // but schema says trigger handles it. Safe to leave to trigger or just rely on trigger.)
                // db.SaveChanges will trigger the DB trigger.

                db.SaveChanges();
                return RedirectToAction("Index", "Tickets"); // Redirect to My Tickets
            }

            return RedirectToAction("Index", "Home");
        }
        // GET: Events/Create
        [Authorize]
        public ActionResult Create()
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);
            
            if (user == null || user.Role != "organizer")
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.VenueID = new SelectList(db.Venues, "VenueID", "VenueName");
            return View();
        }

        // POST: Events/Create
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Event evt)
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null || user.Role != "organizer")
            {
                return RedirectToAction("Index", "Home");
            }

            if (ModelState.IsValid)
            {
                evt.OrganizerUserID = user.UserID;
                evt.CreatedAt = DateTime.Now;
                evt.SoldTicketCount = 0;
                
                db.Events.Add(evt);
                db.SaveChanges();
                return RedirectToAction("Index", "Home");
            }

            ViewBag.VenueID = new SelectList(db.Venues, "VenueID", "VenueName", evt.VenueID);
            return View(evt);
        }
    }
}
