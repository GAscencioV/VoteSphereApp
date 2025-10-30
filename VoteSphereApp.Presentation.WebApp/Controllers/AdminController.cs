using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VoteSphereApp.Core.Application.Interfaces;

namespace VoteSphereApp.Presentation.WebApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly IUserSession _userSession;

        public AdminController(IUserSession userSession)
        {
            _userSession = userSession;
        }

        // GET: AdminController
        public IActionResult Index()
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            return View();
        }

    }
}
