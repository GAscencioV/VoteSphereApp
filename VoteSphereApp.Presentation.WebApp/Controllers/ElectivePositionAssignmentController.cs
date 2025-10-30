using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.Ballot;
using VoteSphereApp.Core.Application.Dtos.Candidate;
using VoteSphereApp.Core.Application.Dtos.ElectivePositionAssignment;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Application.Services;
using VoteSphereApp.Core.Application.ViewModels.Ballot;
using VoteSphereApp.Core.Application.ViewModels.Candidate;
using VoteSphereApp.Core.Application.ViewModels.ElectivePosition;
using VoteSphereApp.Core.Application.ViewModels.ElectivePositionAssignment;
using VoteSphereApp.Core.Application.ViewModels.PoliticalParty;
using VoteSphereApp.Core.Application.ViewModels.User;
using VoteSphereApp.Presentation.WebApp.Helpers;

namespace VoteSphereApp.Presentation.WebApp.Controllers
{
    public class ElectivePositionAssignmentController : Controller
    {
        private readonly IUserSession _userSession;
        private readonly IMapper _mapper;
        private readonly ICandidateService _candidateService;
        private readonly IElectivePositionService _electivePositionService;
        private readonly IBallotService _ballotService;

        public ElectivePositionAssignmentController(IUserSession userSession, IMapper mapper, ICandidateService candidateService, IElectivePositionService electivePositionService, IBallotService ballotService)
        {
            _userSession = userSession;
            _mapper = mapper;
            _candidateService = candidateService;
            _electivePositionService = electivePositionService;
            _ballotService = ballotService;
        }
        // GET: ElectivePositionAssignmentController1
        public async Task<IActionResult> Index()
        {
            if (!_userSession.IsPoliticalLeader())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var user = _userSession.GetUserSession();

            var result = await _ballotService.GetAllByPoliticalPartyId(user.PoliticalPartyId);
            var candidatesList = _mapper.Map<List<BallotViewModel>>(result.Value);
            return View(candidatesList);
        }

        // GET: ElectivePositionAssignmentController1/Create
        public async Task<IActionResult> Assign()
        {
            if (!_userSession.IsPoliticalLeader())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            //var candidateResult = await _candidateService.GetAllWithoutPosition();
            //var politicalPaertiesResult = await _electivePositionService.GetAllActive();
            //ViewBag.Candidates = _mapper.Map<List<CandidateViewModel>>(candidateResult.Value);
            //ViewBag.ElectivePositions = _mapper.Map<List<ElectivePositionViewModel>>(politicalPaertiesResult.Value);
            await SetViewBag();
            return View();
        }

        // POST: ElectivePositionAssignmentController1/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(ElectivePositionAssignmentViewModel viewModel)
        {
            if (!_userSession.IsPoliticalLeader())
            {
                if (!_userSession.HasUser()) return RedirectToRoute(new { controller = "Home", action = "Index" });
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Account", action = "AccessDenied" });
            }

            var candidateResult = await _candidateService.GetAllWithoutPosition();
            var politicalPaertiesResult = await _electivePositionService.GetAllActive();
            ViewBag.Candidates = _mapper.Map<List<CandidateViewModel>>(candidateResult.Value);
            ViewBag.ElectivePositions = _mapper.Map<List<ElectivePositionViewModel>>(politicalPaertiesResult.Value);

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }

                var dtoToCreate = _mapper.Map<ElectivePositionAssignmentDto>(viewModel);
                var result = await _candidateService.Assign(dtoToCreate);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View(viewModel);
                }
                var user = _userSession.GetUserSession();
                var ballot = new BallotDto
                {
                    CandidateId = dtoToCreate.CandidateId,
                    ElectivePositionId = dtoToCreate.ElectivePositionId,
                    PoliticalPartyId = user.PoliticalPartyId
                };

                var balloResult = await _ballotService.Create(ballot);

                return RedirectToAction("Index");
            }
            catch
            {
                return View(viewModel);
            }
        }

        // GET: ElectivePositionAssignmentController1/Edit/5
        public async Task<IActionResult> Unassign(string id)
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

                var vm = _mapper.Map<CandidateViewModel>(result.Value);
                return View(vm);
            }
            catch (Exception)
            {

                throw;
            }
        }

        // POST: ElectivePositionAssignmentController1/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Unassign(CandidateViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }


                var dtoToUassign = _mapper.Map<CandidateDto>(viewModel);
                var result = await _candidateService.Unassign(dtoToUassign);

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

        private async Task SetViewBag()
        {
            var user = _userSession.GetUserSession();
            var myBallot = await _ballotService.GetAllByPoliticalPartyId(user.PoliticalPartyId);
            var occupiedElectivePosition = myBallot.Value.Select(b => b.ElectivePosition.Id).ToList();

            var candidateResult = await _candidateService.GetAllWithoutPosition();
            var politicalPaertiesResult = await _electivePositionService.GetAllActive();
            ViewBag.Candidates = _mapper.Map<List<CandidateViewModel>>(candidateResult.Value);
            ViewBag.ElectivePositions = _mapper.Map<List<ElectivePositionViewModel>>(politicalPaertiesResult.Value.Where(e => !occupiedElectivePosition.Contains(e.Id)));
        }
    }
}
