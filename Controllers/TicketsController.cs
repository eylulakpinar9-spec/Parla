using System;
using System.Linq;
using System.Web.Mvc;
using Pasla.Models;

namespace Pasla.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {
        private PaslaDBEntities db = new PaslaDBEntities();

        // GET: Tickets (My Tickets)
        public ActionResult Index()
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            // Fetch owned tickets with Event details
            var myTickets = db.Tickets.Include("Event")
                                      .Where(t => t.UserID == user.UserID)
                                      .OrderByDescending(t => t.LastModifiedAt)
                                      .ToList();

            return View(myTickets);
        }

        // GET: Tickets/Transfer/5
        public ActionResult Transfer(int id)
        {
            var ticket = db.Tickets.Find(id);
            var userEmail = User.Identity.Name;
            
            // Security Check
            // Depending on lazy loading, ticket.Owner might be null if not loaded. 
            // Better to use explicit load or check UserID if possible, but let's assume lazy loading works or fix navigation.
            // ticket.Owner is virtual so it should lazy load if context is alive.
            if (ticket.Owner == null) 
            {
               db.Entry(ticket).Reference(t => t.Owner).Load();
            }

            if (ticket.Owner.Email != userEmail) return HttpNotFound();

            return View(ticket);
        }

        // POST: Tickets/InitiateTransfer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InitiateTransfer(int ticketId, string receiverEmail)
        {
            var ticket = db.Tickets.Find(ticketId);
            var sender = db.Users.FirstOrDefault(u => u.Email == User.Identity.Name);
            var receiver = db.Users.FirstOrDefault(u => u.Email == receiverEmail);

            if (receiver == null)
            {
                ModelState.AddModelError("", "User not found.");
                return View("Transfer", ticket);
            }

            if (ticket.Status != "Active")
            {
                ModelState.AddModelError("", "Ticket is not active.");
                return View("Transfer", ticket);
            }

            // Create Transfer Record
            var transfer = new Transfer
            {
                TicketID = ticket.TicketID,
                SenderID = sender.UserID,
                ReceiverID = receiver.UserID,
                Status = "Pending",
                TransferDate = DateTime.Now
            };
            db.Transfers.Add(transfer);

            // Update Ticket Status
            ticket.Status = "PendingTransfer";
            
            // Notify Receiver
            db.Notifications.Add(new Notification 
            {
                UserID = receiver.UserID,
                Message = "You have a new ticket transfer request from " + sender.Name,
                NotificationDate = DateTime.Now
            });

            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
