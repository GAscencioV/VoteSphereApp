using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.Candidate;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Application.Services;
using VoteSphereApp.Core.Application.ViewModels.Candidate;
using VoteSphereApp.Core.Application.ViewModels.Citizen;
using VoteSphereApp.Core.Application.ViewModels.PoliticalParty;
using VoteSphereApp.Presentation.WebApp.Helpers;

namespace VoteSphereApp.Presentation.WebApp.Controllers
{
    public class CandidateController : Controller
    {
        private readonly IUserSession _userSession;
        private readonly IMapper _mapper;
        private readonly ICandidateService _candidateService;

        public CandidateController(IUserSession userSession, IMapper mapper, ICandidateService candidateService)
        {
            _userSession = userSession;
            _mapper = mapper;
            _candidateService = candidateService;
        }

        // GET: CandidateController
        public async Task<IActionResult> Index()
        {
            if (!_userSession.IsPoliticalLeader())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var user = _userSession.GetUserSession();

            var result = await _candidateService.GetAllByPoliticalPartyId(user.PoliticalPartyId);
            var candidatesList = _mapper.Map<List<CandidateViewModel>>(result.Value);
            return View(candidatesList);
        }

        // GET: CandidateController/Create
        public ActionResult Create()
        {
            if (!_userSession.IsPoliticalLeader())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }
            return View();
        }

        // POST: CandidateController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCandidateViewModel viewModel)
        {
            if (!_userSession.IsPoliticalLeader())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }

                var user = _userSession.GetUserSession();

                var dtoToCreate = _mapper.Map<CandidateDto>(viewModel);
                dtoToCreate.ProfileImage = "Provisional info";
                dtoToCreate.PoliticalPartyId = user.PoliticalPartyId;

                var result = await _candidateService.Create(dtoToCreate);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View(viewModel);
                }

                dtoToCreate.Id = result.Value.Id;
                dtoToCreate.ProfileImage = FileManager.Upload(viewModel.ProfileImage, dtoToCreate.Id, "Candidate");

                var uploadResult = await _candidateService.Update(dtoToCreate);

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

        // GET: CandidateController/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (!_userSession.IsPoliticalLeader())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }
            try
            {
                var result = await _candidateService.GetById(id);
                if (result.IsFailure)
                {
                    return View("Index");
                }

                var vm = _mapper.Map<UpdateCandidateViewModel>(result.Value);
                return View(vm);
            }
            catch (Exception)
            {

                throw;
            }
        }

        // POST: CandidateController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateCandidateViewModel viewModel)
        {
            if (!_userSession.IsPoliticalLeader())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }

                var resultOriginalDto = await _candidateService.GetById(viewModel.Id);

                if (resultOriginalDto.IsFailure)
                {
                    ViewBag.Message = resultOriginalDto.Error.Description;
                    return View(viewModel);
                }

                string? currentPath = resultOriginalDto.Value.ProfileImage != null ? resultOriginalDto.Value.ProfileImage : "";

                var dtoToEdit = _mapper.Map<CandidateDto>(viewModel);
                dtoToEdit.ProfileImage = FileManager.Upload(viewModel.ProfileImage, viewModel.Id, "PoliticalParty", true, currentPath);

                var result = await _candidateService.Update(dtoToEdit);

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

        // GET: CandidateController/Delete/5
        public async Task<ActionResult> ChangeStatus(string id)
        {
            if (!_userSession.IsPoliticalLeader())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var result = await _candidateService.GetById(id);
            var vm = _mapper.Map<CreateCandidateViewModel>(result.Value);
            return View(vm);
        }

        // POST: CandidateController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangeStatus(CreateCandidateViewModel viewModel)
        {
            if (!_userSession.IsPoliticalLeader())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            try
            {
                var dtoToChangeStatus = await _candidateService.GetById(viewModel.Id);
                var result = await _candidateService.ChangeStatus(dtoToChangeStatus.Value);

                if (result.IsFailure)
                {
                    RedirectToAction("Index");
                }
                return RedirectToAction("Index");
            }
            catch(Exception e)
            {
                ViewBag.Message = e.Message;
                return View(viewModel);
            }
        }
    }
}
