using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.Citizen;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Application.Services;
using VoteSphereApp.Core.Application.ViewModels.Citizen;
using VoteSphereApp.Core.Application.ViewModels.PoliticalParty;
using VoteSphereApp.Presentation.WebApp.Helpers;

namespace VoteSphereApp.Presentation.WebApp.Controllers
{
    public class PoliticalPartyController : Controller
    {
        private readonly IPoliticalPartyService _politicalPartyService;
        private readonly IMapper _mapper;
        private readonly IUserSession _userSession;

        public PoliticalPartyController(IUserSession userSession, IPoliticalPartyService politicalPartyService, IMapper mapper)
        {
            _userSession = userSession;
            _politicalPartyService = politicalPartyService;
            _mapper = mapper;
        }

        // GET: PoliticalPartyController
        public async Task<IActionResult> Index()
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var result = await _politicalPartyService.GetAll();
            var politicalPartyList = _mapper.Map<List<PoliticalPartyViewModel>>(result.Value);
            return View(politicalPartyList);
        }

        // GET: PoliticalPartyController/Create
        public IActionResult Create()
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            return View();
        }

        // POST: PoliticalPartyController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePoliticalPartyViewModel viewModel)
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

                var dtoToCreate = _mapper.Map<PoliticalPartyDto>(viewModel);
                dtoToCreate.Logo = "Provisional info";
                var result = await _politicalPartyService.Create(dtoToCreate);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View(viewModel);
                }

                dtoToCreate.Id = result.Value.Id;
                dtoToCreate.Logo = FileManager.Upload(viewModel.Logo, dtoToCreate.Id, "PoliticalParty");

                var uploadResult = await _politicalPartyService.Update(dtoToCreate);

                if (uploadResult.IsFailure)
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

        // GET: PoliticalPartyController/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            try
            {
                var result = await _politicalPartyService.GetById(id);
                if (result.IsFailure)
                {
                    return View("Index");
                }

                var vm = _mapper.Map<UpdatePoliticalPartyViewModel>(result.Value);
                return View(vm);
            }
            catch (Exception)
            {

                throw;
            }
        }

        // POST: PoliticalPartyController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdatePoliticalPartyViewModel viewModel)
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

                var resultOriginalDto = await _politicalPartyService.GetById(viewModel.Id);

                if (resultOriginalDto.IsFailure)
                {
                    ViewBag.Message = resultOriginalDto.Error.Description;
                    return View(viewModel);
                }

                string? currentPath = resultOriginalDto.Value.Logo != null ? resultOriginalDto.Value.Logo : "";

                var dtoToEdit = _mapper.Map<PoliticalPartyDto>(viewModel);
                dtoToEdit.Logo = FileManager.Upload(viewModel.Logo, viewModel.Id, "PoliticalParty", true, currentPath);

                var result = await _politicalPartyService.Update(dtoToEdit);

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

        // GET: PoliticalPartyController/Delete/5
        public async Task<IActionResult> ChangeStatus(string id)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var result = await _politicalPartyService.GetById(id);
            var vm = _mapper.Map<CreatePoliticalPartyViewModel>(result.Value);
            return View(vm);
        }

        // POST: PoliticalPartyController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(CreatePoliticalPartyViewModel viewModel)
        {
            if (!_userSession.IsAdmin())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            try
            {
                var dtoToChangeStatus = _mapper.Map<PoliticalPartyDto>(viewModel);
                var result = await _politicalPartyService.ChangeStatus(dtoToChangeStatus);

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
