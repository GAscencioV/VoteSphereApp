using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.Citizen;
using VoteSphereApp.Core.Application.Dtos.ElectivePosition;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Application.Services;
using VoteSphereApp.Core.Application.ViewModels.Citizen;
using VoteSphereApp.Core.Application.ViewModels.ElectivePosition;

namespace VoteSphereApp.Presentation.WebApp.Controllers
{
    public class CitizenController : Controller
    {
        private readonly ICitizenService _citizenService;
        private readonly IMapper _mapper;
        private readonly IUserSession _userSession;

        public CitizenController(IUserSession userSession, IMapper mapper, ICitizenService citizenService)
        {
            _userSession = userSession;
            _mapper = mapper;
            _citizenService = citizenService;
        }

        // GET: CitizenController
        public async Task<IActionResult> Index()
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var result = await _citizenService.GetAll();
            var citizenList = _mapper.Map<List<CitizenViewModel>>(result.Value);
            return View(citizenList);
        }

        // GET: CitizenController/Create
        public IActionResult Create()
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            SaveCitizenViewModel viewModel = new();
            return View("Save", viewModel);
        }

        // POST: CitizenController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaveCitizenViewModel viewModel)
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

                var dtoToCreate = _mapper.Map<CitizenDto>(viewModel);
                var result = await _citizenService.Create(dtoToCreate);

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

        // GET: CitizenController/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            try
            {
                var result = await _citizenService.GetById(id);
                if (result.IsFailure)
                {
                    return View("Index");
                }

                var vm = _mapper.Map<SaveCitizenViewModel>(result.Value);
                return View("Save", vm);
            }
            catch (Exception)
            {

                throw;
            }
        }

        // POST: CitizenController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SaveCitizenViewModel viewModel)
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

                var dtoToEdit = _mapper.Map<CitizenDto>(viewModel);
                var result = await _citizenService.Update(dtoToEdit);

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

        // GET: CitizenController/Delete/5
        public async Task<IActionResult> ChangeStatus(string id)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var result = await _citizenService.GetById(id);
            var vm = _mapper.Map<SaveCitizenViewModel>(result.Value);
            return View(vm);
        }

        // POST: CitizenController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangeStatus(SaveCitizenViewModel viewModel)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            try
            {
                var dtoToChangeStatus = _mapper.Map<CitizenDto>(viewModel);
                var result = await _citizenService.ChangeStatus(dtoToChangeStatus);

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
