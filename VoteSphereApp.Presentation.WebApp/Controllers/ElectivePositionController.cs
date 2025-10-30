using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.ElectivePosition;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Application.ViewModels.ElectivePosition;

namespace VoteSphereApp.Presentation.WebApp.Controllers
{
    public class ElectivePositionController : Controller
    {
        private readonly IElectivePositionService _electivePositionService;
        private readonly IMapper _mapper;
        private readonly IUserSession _userSession;


        public ElectivePositionController(IElectivePositionService electivePositionService, IMapper mapper, IUserSession userSession)
        {
            _electivePositionService = electivePositionService;
            _mapper = mapper;
            _userSession = userSession;
        }

        // GET: ElectivePositionController
        public async Task<IActionResult> Index()
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var result = await _electivePositionService.GetAll();
            var electivePositionList = _mapper.Map<List<ElectivePositionViewModel>>(result.Value);
            return View(electivePositionList);
        }

        // GET: ElectivePositionController/Create
        public IActionResult Create()
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            SaveElectivePositionViewModel viewModel = new();
            return View("Save", viewModel);
        }

        // POST: ElectivePositionController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaveElectivePositionViewModel viewModel)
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
                    return View("Save", viewModel);
                }
                var dtoToCreate = _mapper.Map<ElectivePositionDto>(viewModel);
                var result = await _electivePositionService.Create(dtoToCreate);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View("Save", viewModel);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View("Save", viewModel);
            }
        }

        // GET: ElectivePositionController/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            try
            {
                var result = await _electivePositionService.GetById(id);
                if (result.IsFailure)
                {
                    return View("Index");
                }

                var vm = _mapper.Map<SaveElectivePositionViewModel>(result.Value);
                return View("Save", vm);
            }
            catch (Exception)
            {

                throw;
            }

        }

        // POST: ElectivePositionController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SaveElectivePositionViewModel viewModel)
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
                    return View("Save", viewModel);
                }

                var dtoToEdit = _mapper.Map<ElectivePositionDto>(viewModel);
                var result = await _electivePositionService.Update(dtoToEdit);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View("Save", viewModel);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: ElectivePositionController/Delete/5
        public async Task<IActionResult> ChangeStatus(string id)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var result = await _electivePositionService.GetById(id);
            var vm = _mapper.Map<SaveElectivePositionViewModel>(result.Value);
            return View(vm);
        }

        // POST: ElectivePositionController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(SaveElectivePositionViewModel viewModel)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            try
            {
                var dtoToChangeStatus = _mapper.Map<ElectivePositionDto>(viewModel);
                var result = await _electivePositionService.ChangeStatus(dtoToChangeStatus);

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
