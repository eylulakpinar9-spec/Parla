using System.Linq;
using System.Web.Mvc;
using Pasla.Models;

namespace Pasla.Controllers
{
    public class NotificationsController : Controller
    {
        private PaslaDBEntities db = new PaslaDBEntities();

        // GET: Notifications
        [Authorize]
        public ActionResult Index()
        {
            var userEmail = User.Identity.Name;
            var user = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (user == null) return RedirectToAction("Login", "Account");

            var notifications = db.Notifications.Where(n => n.UserID == user.UserID)
                                                .OrderByDescending(n => n.NotificationDate)
                                                .ToList();
            return View(notifications);
        }
    }
}
