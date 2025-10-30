using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.Account;
using VoteSphereApp.Core.Application.Helpers;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Application.ViewModels.Account;
using VoteSphereApp.Core.Application.ViewModels.User;

namespace VoteSphereApp.Presentation.WebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly IMapper _mapper;
        private readonly IUserSession _userSession;

        public AccountController(IAccountService accountService, IMapper mapper, IUserSession userSession)
        {
            _accountService = accountService;
            _mapper = mapper;
            _userSession = userSession;
        }

        // GET: AccountController
        public ActionResult Index()
        {
            if (_userSession.HasUser())
            {
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Admin", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "PoliticalLeader", action = "Index" });
            }

            return View();
        }

        // POST: AccountController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel viewModel)
        {
            if (_userSession.HasUser())
            {
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Admin", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "PoliticalLeader", action = "Index" });
            }

            try
            {
                if (!ModelState.IsValid)
                {
                    return View("Index", viewModel);
                }

                var loginDto = _mapper.Map<LoginDto>(viewModel);

                var result = await _accountService.LoginAsync(loginDto);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View("Index", viewModel);
                }

                var userViewModel = _mapper.Map<UserViewModel>(result.Value);

                HttpContext.Session.Set<UserViewModel>("User", userViewModel);

                if (userViewModel.Role == Core.Domain.Enums.Role.ADMIN)
                {
                    return RedirectToRoute(new { controller = "Admin", action ="Index"});

                }
                if (userViewModel.Role == Core.Domain.Enums.Role.POLITICAL_LEADER)
                {
                    return RedirectToRoute(new { controller = "PoliticalLeader", action = "Index" });

                }

                return RedirectToAction(nameof(Index));
            }
            catch(Exception e)
            {
                ViewBag.Message = e.Message;
                return View("Index", viewModel);
            }
        }

        public IActionResult Logout()
        {
            if (!_userSession.HasUser())
            {
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }
            HttpContext.Session.Remove("User");
            return RedirectToRoute(new { controller = "Home", action = "Index" });
        }

        public IActionResult AccessDenied()
        {
            if (!_userSession.HasUser())
            {
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }

            var user = _userSession.GetUserSession();
            return View(user);
        }

        // GET: AccountController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AccountController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AccountController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AccountController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
