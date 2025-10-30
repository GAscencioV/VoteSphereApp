using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.ElectivePosition;
using VoteSphereApp.Core.Application.Dtos.User;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Application.Services;
using VoteSphereApp.Core.Application.ViewModels.User;

namespace VoteSphereApp.Presentation.WebApp.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly IUserSession _userSession;
        public UserController(IUserService userService, IMapper mapper, IUserSession userSession)
        {
            _userService = userService;
            _mapper = mapper;
            _userSession = userSession;
        }

        // GET: UserController
        public async Task<IActionResult> Index()
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var result = await _userService.GetAll();
            var userList = _mapper.Map<List<UserViewModel>>(result.Value);
            return View(userList);
        }

        // GET: UserController/Create
        public IActionResult Create()
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(CreateUserViewModel viewModel)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }
                var dtoToCreate = _mapper.Map<UserDto>(viewModel);
                var result = await _userService.Create(dtoToCreate);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View(viewModel);
                }

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: UserController/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var result = await _userService.GetById(id);

            if (result.IsFailure)
            {
                ViewBag.Message = result.Error.Description;
                return RedirectToAction("Index");
            }

            return View(_mapper.Map<EditUserViewModel>(result.Value));
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserViewModel viewModel)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }

                var dtoToUpdate = _mapper.Map<UserDto>(viewModel);
                var result = await _userService.Update(dtoToUpdate);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View(viewModel);
                }
                return RedirectToAction("Index");
            }
            catch(Exception e)
            {
                ViewBag.Message = e.Message;
                return View();
            }
        }

        // GET: UserController/Delete/5
        public async Task<IActionResult> ChangeStatus(string id)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var result = await _userService.GetById(id);

            if (result.IsFailure)
            {
                ViewBag.Message = result.Error.Description;
                return View("Index");
            }

            return View(_mapper.Map<CreateUserViewModel>(result.Value));
        }

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(CreateUserViewModel viewModel)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            try
            {
                var dtoToChangeStatus = _mapper.Map<UserDto>(viewModel);
                var result = await _userService.ChangeStatus(dtoToChangeStatus);

                if (result.IsFailure)
                {
                    RedirectToAction("Index");
                }
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
