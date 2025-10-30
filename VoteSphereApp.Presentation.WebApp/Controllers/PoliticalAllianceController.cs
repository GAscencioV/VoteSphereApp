using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.Candidate;
using VoteSphereApp.Core.Application.Dtos.PoliticalAllianceRelationship;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Application.Services;
using VoteSphereApp.Core.Application.ViewModels.PoliticalAllianceRelationship;
using VoteSphereApp.Core.Application.ViewModels.PoliticalParty;
using VoteSphereApp.Core.Domain.Enums;
using VoteSphereApp.Presentation.WebApp.Helpers;

namespace VoteSphereApp.Presentation.WebApp.Controllers
{
    public class PoliticalAllianceController : Controller
    {
        private readonly IUserSession _userSession;
        private readonly IMapper _mapper;
        private readonly IPoliticalAllianceRelationshipService _politicalAllianceService;
        private readonly IPoliticalPartyService _politicalPartyService;

        public PoliticalAllianceController(IUserSession userSession, IMapper mapper, IPoliticalAllianceRelationshipService politicalAllianceService, IPoliticalPartyService politicalPartyService)
        {
            _userSession = userSession;
            _mapper = mapper;
            _politicalAllianceService = politicalAllianceService;
            _politicalPartyService = politicalPartyService;
        }
        // GET: PoliticalAllianceController
        public async Task<IActionResult> Index()
        {
            if (!_userSession.IsPoliticalLeader())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var user = _userSession.GetUserSession();

            var result = await _politicalAllianceService.GetAllRelatedToId(user.PoliticalPartyId);

            if (result.IsFailure)
            {
                ViewBag.Message = result.Error.Description;
                return View(new MainPoliticalAllianceViewModels());
            }
            var allAllies = result.Value.Where(pra => pra.Status == AllianceRequestStatus.ACCEPTED).ToList();
            var allPending = result.Value.Where(pra => pra.InvitedPoliticalPartyId == user.PoliticalPartyId && pra.Status == AllianceRequestStatus.PENDING).ToList();
            var allSent = result.Value.Where(pra => pra.MainPoliticalPartyId == user.PoliticalPartyId).ToList();

            var viewModel = new MainPoliticalAllianceViewModels
            {
                AllAllies = _mapper.Map<ICollection<PoliticalAllianceRelationshipViewModel>>(allAllies),
                AllPendings = _mapper.Map<ICollection<PoliticalAllianceRelationshipViewModel>>(allPending),
                AllSent = _mapper.Map<ICollection<PoliticalAllianceRelationshipViewModel>>(allSent)
            };

            return View(viewModel);
        }

        // GET: PoliticalAllianceController/Create
        public async Task<IActionResult> Create()
        {
            if (!_userSession.IsPoliticalLeader())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }
            var resultList = await _politicalPartyService.GetAll();
            ViewBag.PoliticalParties = _mapper.Map<ICollection<PoliticalPartyViewModel>>(resultList.Value);
            return View();
        }

        // POST: PoliticalAllianceController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePoliticalAllianceRelationshipViewModel viewModel)
        {
            if (!_userSession.IsPoliticalLeader())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var resultList = await _politicalPartyService.GetAll();
            ViewBag.PoliticalParties = _mapper.Map<ICollection<PoliticalPartyViewModel>>(resultList.Value);

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }

                var user = _userSession.GetUserSession();

                var dtoToCreate = _mapper.Map<PoliticalAllianceRelationshipDto>(viewModel);
                dtoToCreate.MainPoliticalPartyId = user.PoliticalPartyId;

                var result = await _politicalAllianceService.Create(dtoToCreate);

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
                return View(viewModel);
            }
        }

        // GET: PoliticalAllianceController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: PoliticalAllianceController/Edit/5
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

        // GET: PoliticalAllianceController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PoliticalAllianceController/Delete/5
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
