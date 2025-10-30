using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using VoteSphereApp.Core.Application.Commons.Error;
using VoteSphereApp.Core.Application.Dtos.User;
using VoteSphereApp.Core.Application.Dtos.Vote;
using VoteSphereApp.Core.Application.Helpers;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Application.Services;
using VoteSphereApp.Core.Application.ViewModels.Ballot;
using VoteSphereApp.Core.Application.ViewModels.Citizen;
using VoteSphereApp.Core.Application.ViewModels.ElectivePosition;
using VoteSphereApp.Core.Application.ViewModels.User;
using VoteSphereApp.Core.Application.ViewModels.Vote;

namespace VoteSphereApp.Presentation.WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUserSession _userSession;
        private readonly IVoteService _voteService;
        private readonly IElectionService _electionService;
        private readonly IElectivePositionService _electivePositionService;
        private readonly IBallotService _ballotService;
        private readonly ISessionVote _sessionVote;
        private readonly IMapper _mapper;

        public HomeController(IUserSession userSession, IVoteService voteService, IMapper mapper, IElectionService electionService, IElectivePositionService electivePositionService, IBallotService ballotService, ISessionVote sessionVote)
        {
            _userSession = userSession;
            _voteService = voteService;
            _mapper = mapper;
            _electionService = electionService;
            _electivePositionService = electivePositionService;
            _ballotService = ballotService;
            _sessionVote = sessionVote;
        }

        public IActionResult Index(BaseError? baseError = null)
        {
            if (_userSession.HasUser())
            {
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Admin", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "PoliticalLeader", action = "Index" });
            }

            if (baseError != null) ViewBag.Message = baseError.Description;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ValidateDNIViewModel viewModel)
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
                    return View(viewModel);
                }

                //var dtoToValidate = _mapper.Map<VoteDto>(viewModel);
                var result = await _voteService.ValidateDNI(viewModel.DNI);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View(viewModel);
                }

                return RedirectToAction("Validate", _mapper.Map<CitizenViewModel>(result.Value));
            }
            catch
            {
                return View("Save", viewModel);
            }
        }

        // GET: ElectivePositionController/Validate/
        public async Task<IActionResult> Validate(CitizenViewModel citizen)
        {
            if (_userSession.HasUser())
            {
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Admin", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "PoliticalLeader", action = "Index" });
            }


            var vm = new ValidateDNIImageViewModel { Citizen = citizen };
            return View(vm);
        }

        // POST: ElectivePositionController/validate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Validate(ValidateDNIImageViewModel viewModel)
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
                    return View(viewModel);
                }

                var result = await _voteService.ValidateOCR(_mapper.Map<ValidateDNIImageDto>(viewModel));

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View(viewModel);
                }
                return RedirectToAction("VoteLobby", viewModel.Citizen);
            }
            catch
            {
                return View();
            }
        }

        public async Task<IActionResult> VoteLobby(CitizenViewModel? citizen = null)
        {
            if (_userSession.HasUser())
            {
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Admin", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "PoliticalLeader", action = "Index" });
            }



            if(citizen.Id != null)
            {
                var electionResult = await _electionService.GetActiveElection();
                if (electionResult.IsFailure) return RedirectToAction("Index");

                var voteViewModel = new VoteViewModel
                {
                    CitizenId = citizen.Id,
                    ElectionId = electionResult.Value.Id,
                    Ballots = new List<BallotViewModel>()
                };

                HttpContext.Session.Set<VoteViewModel>("Vote", voteViewModel);
            }
            var result = await _electivePositionService.GetAllActive();
            var allElectivePositions = _mapper.Map<List<ElectivePositionViewModel>>(result.Value);

            return View(allElectivePositions);
        }

        public async Task<IActionResult> VoteSelection(string id)
        {
            if (_userSession.HasUser())
            {
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Admin", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "PoliticalLeader", action = "Index" });
            }

            var result = await _ballotService.GetAllActive();

            var BallotDto = result.Value.Where(b => b.ElectivePositionId == id).ToList();
            
            return View(_mapper.Map<List<BallotViewModel>>(result.Value));
        }

        public async Task<IActionResult> SaveVote(string id)
        {
            if (_userSession.HasUser())
            {
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Admin", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "PoliticalLeader", action = "Index" });
            }
            var ballot = await _ballotService.GetById(id);

            if (ballot.IsFailure) return RedirectToAction("VoteLobby"); 

            var vote = _sessionVote.GetSessionVote();
            vote.Ballots.Add(_mapper.Map<BallotViewModel>(ballot.Value));

            HttpContext.Session.Remove("Vote");
            HttpContext.Session.Set<VoteViewModel>("Vote", vote);

            
            return RedirectToAction("VoteLobby");
        }

        public async Task<IActionResult> EndVote()
        {
            if (_userSession.HasUser())
            {
                if (_userSession.IsAdmin()) return RedirectToRoute(new { controller = "Admin", action = "Index" });
                if (_userSession.IsPoliticalLeader()) return RedirectToRoute(new { controller = "PoliticalLeader", action = "Index" });
            }


            var missing = await MissingElectivePosition();

            if (missing != null)
            {
                ViewBag.Message = missing;
                var result = await _electivePositionService.GetAllActive();
                var allElectivePositions = _mapper.Map<List<ElectivePositionViewModel>>(result.Value);

                return View("VoteLobby",allElectivePositions);
            }

            var vote = _sessionVote.GetSessionVote();
            vote.BallotsId = vote.Ballots.Select(b => b.Id).ToList();
            var voteResult = await _voteService.Create(_mapper.Map<VoteDto>(vote));

            if (voteResult.IsFailure)
            {
                ViewBag.Message = missing;
                var result = await _electivePositionService.GetAllActive();
                var allElectivePositions = _mapper.Map<List<ElectivePositionViewModel>>(result.Value);

                return View("VoteLobby", allElectivePositions);
            }

            HttpContext.Session.Remove("Vote");

            return View("Thanks");
        }

        private async Task<string?> MissingElectivePosition()
        {
            bool isMissing = false;
            string message = "You are missing the elective position: - ";

            var vote = _sessionVote.GetSessionVote();
            var result = await _electivePositionService.GetAllActive();
            var allBallotElectivePosition = vote.Ballots.Select(b => b.ElectivePositionId.ToString()).ToList();

            foreach (var item in result.Value)
            {
                if (!allBallotElectivePosition.Contains(item.Id))
                {
                    isMissing = true;
                    message += $"{item.Name} - ";
                }
            }

            if (!isMissing) return null;
            return message;
        }

    }
}
