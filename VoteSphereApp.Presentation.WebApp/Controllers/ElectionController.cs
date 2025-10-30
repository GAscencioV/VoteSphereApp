using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.Citizen;
using VoteSphereApp.Core.Application.Dtos.Election;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Application.Services;
using VoteSphereApp.Core.Application.ViewModels.Citizen;
using VoteSphereApp.Core.Application.ViewModels.Election;

namespace VoteSphereApp.Presentation.WebApp.Controllers
{
    public class ElectionController : Controller
    {
        private readonly IUserSession _userSession;
        private readonly IMapper _mapper;
        private readonly IElectionService _electionService;

        public ElectionController(IUserSession userSession, IMapper mapper, IElectionService electionService)
        {
            _userSession = userSession;
            _mapper = mapper;
            _electionService = electionService;
        }
        // GET: ElectionController
        public async Task<IActionResult> Index()
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var result = await _electionService.GetAll();
            var citizenList = _mapper.Map<List<ElectionViewModel>>(result.Value);
            return View(citizenList);
        }

        // GET: ElectionController/Create
        public IActionResult Create()
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }
            return View();
        }

        // POST: ElectionController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateElectionViewModel viewModel)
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

                var dtoToCreate = _mapper.Map<ElectionDto>(viewModel);
                var result = await _electionService.Create(dtoToCreate);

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

        // GET: ElectionController/Edit/5
        public async Task<IActionResult> End(string id)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var result = await _electionService.GetById(id);
            var vm = _mapper.Map<CreateElectionViewModel>(result.Value);
            return View(vm);
        }

        // POST: ElectionController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> End(CreateElectionViewModel viewModel)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            try
            {
                var dtoToChangeStatus = _mapper.Map<ElectionDto>(viewModel);
                var result = await _electionService.ChangeStatus(dtoToChangeStatus);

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

        // GET: ElectionController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ElectionController/Delete/5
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
