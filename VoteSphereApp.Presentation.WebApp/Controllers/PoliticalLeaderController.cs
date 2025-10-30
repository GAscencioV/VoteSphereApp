using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VoteSphereApp.Core.Application.Interfaces;

namespace VoteSphereApp.Presentation.WebApp.Controllers
{
    public class PoliticalLeaderController : Controller
    {
        private readonly IUserSession _userSession;

        public PoliticalLeaderController(IUserSession userSession)
        {
            _userSession = userSession;
        }

        // GET: PoliticalLeaderController
        public IActionResult Index()
        {
            if (!_userSession.IsPoliticalLeader())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }
            return View();
        }
    }
}
