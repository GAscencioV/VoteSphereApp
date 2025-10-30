using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.Citizen;
using VoteSphereApp.Core.Application.Dtos.PoliticalLeaderAssignment;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Application.Services;
using VoteSphereApp.Core.Application.ViewModels.Citizen;
using VoteSphereApp.Core.Application.ViewModels.PoliticalLeaderAssignment;
using VoteSphereApp.Core.Application.ViewModels.PoliticalParty;
using VoteSphereApp.Core.Application.ViewModels.User;

namespace VoteSphereApp.Presentation.WebApp.Controllers
{
    public class PoliticalLeaderAssignmentController : Controller
    {
        private readonly IPoliticalLeaderAssignmentService _politicalLeaderAssignmentService;
        private readonly IMapper _mapper;
        private readonly IUserSession _userSession;
        private readonly IUserService _userService;
        private readonly IPoliticalPartyService _politicalPartyService;

        public PoliticalLeaderAssignmentController(IUserSession userSession, IMapper mapper, IPoliticalLeaderAssignmentService politicalLeaderAssignmentService, IPoliticalPartyService politicalPartyService, IUserService userService)
        {
            _politicalLeaderAssignmentService = politicalLeaderAssignmentService;
            _mapper = mapper;
            _userSession = userSession;
            _politicalPartyService = politicalPartyService;
            _userService = userService;
        }
        // GET: PoliticalLeaderAssignmentController
        public async Task<IActionResult> Index()
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var result = await _userService.GetAllWithPoliticalParty();
            var viewModelList = _mapper.Map<List<UserViewModel>>(result.Value);
            return View(viewModelList);
        }

        // GET: PoliticalLeaderAssignmentController/Create
        public async Task<IActionResult> Assign()
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }
            var usersResult = await _userService.GetAllWithoutPoliticalParty();
            var politicalPaertiesResult = await _politicalPartyService.GetAll();
            ViewBag.Users = _mapper.Map<List<UserViewModel>>(usersResult.Value);
            ViewBag.PoliticalParties = _mapper.Map<List<PoliticalPartyViewModel>>(politicalPaertiesResult.Value);
            return View();
        }

        // POST: PoliticalLeaderAssignmentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Assign(CreatePoliticalLeaderAssignmentViewModel viewModel)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var usersResult = await _userService.GetAllWithoutPoliticalParty();
            var politicalPaertiesResult = await _politicalPartyService.GetAll();
            ViewBag.Users = _mapper.Map<List<UserViewModel>>(usersResult.Value);
            ViewBag.PoliticalParties = _mapper.Map<List<PoliticalPartyViewModel>>(politicalPaertiesResult.Value);

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }

                var dtoToCreate = _mapper.Map<PoliticalLeaderAssignmentDto>(viewModel);
                //var result = await _politicalLeaderAssignmentService.Create(dtoToCreate);
                var result = await _userService.AssignPoliticalParty(dtoToCreate);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View(viewModel);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View(viewModel);
            }
        }

        // GET: PoliticalLeaderAssignmentController/Delete/5
        public async Task<IActionResult> Unassign(string id)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            try
            {
                var result = await _userService.GetById(id);
                if (result.IsFailure)
                {
                    return View("Index");
                }

                var vm = _mapper.Map<UserViewModel>(result.Value);
                return View(vm);
            }
            catch (Exception)
            {

                throw;
            }
        }

        // POST: PoliticalLeaderAssignmentController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unassign(UserViewModel viewModel)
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

                var userResult = await _userService.GetById(viewModel.Id.ToString());
                var result = await _userService.UnassignPoliticalParty(userResult.Value);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View(viewModel);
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
