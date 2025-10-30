using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Error;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.Election;
using VoteSphereApp.Core.Application.Dtos.ElectivePosition;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Domain.Entities;
using VoteSphereApp.Core.Domain.Interfaces;

namespace VoteSphereApp.Core.Application.Services
{
    public class ElectionService : BaseService<ElectionDto, Election>, IElectionService
    {
        private readonly IElectionRepository _electionRepository;
        private readonly IElectivePositionRepository _electivePositionRepository;
        private readonly IPoliticalPartyRepository _politicalPartyRepository;
        private readonly IBallotRepository _ballotRepository;
        private readonly IMapper _mapper;

        public ElectionService(IElectionRepository repository, IMapper mapper, IElectivePositionRepository electivePositionRepository, IPoliticalPartyRepository politicalPartyRepository, IBallotRepository ballotRepository) : base(repository, mapper)
        {
            _electionRepository = repository;
            _mapper = mapper;
            _electivePositionRepository = electivePositionRepository;
            _politicalPartyRepository = politicalPartyRepository;
            _ballotRepository = ballotRepository;
        }

        public override async Task<Result<ElectionDto>> Create(ElectionDto dtoToCreate)
        {
            var allActivePositions = await _electivePositionRepository.GetAllActiveAsync();
            if (allActivePositions.Count == 0) return Result<ElectionDto>.Failure(ElectionError.NoActiveElectivePosition);

            var allActivePoliticalParties = await _politicalPartyRepository.GetAllActiveAsync();
            if (allActivePoliticalParties.Count <= 1) return Result<ElectionDto>.Failure(ElectionError.NotEnoughPoliticalPartiesActive);

            var missingElectivePosition = await MissingElectivePosition(allActivePositions, allActivePoliticalParties);
            if(missingElectivePosition != null) return Result<ElectionDto>.Failure(ElectionError.PoliticalPartyMissingElectivePosition(missingElectivePosition));

            return await base.Create(dtoToCreate);
        }

        public async Task<Result<ElectionDto>> GetActiveElection()
        {
            var election = await _electionRepository.GetActiveElection();

            if (election == null) Result<ElectionDto>.Failure(GenericError.NotFound);

            return Result<ElectionDto>.Success(_mapper.Map<ElectionDto>(election));
        }

        private async Task<ElectionErrorDto>? MissingElectivePosition(ICollection<ElectivePosition> electivePositions, ICollection<PoliticalParty> politicalParties)
        {
            var allBallots = await _ballotRepository.GetAllActiveAsync();
            foreach (var political in politicalParties)
            {
                var politicalPartyElectivePositions = allBallots.Where(b => b.PoliticalPartyId == political.Id).Select(b => b.ElectivePositionId).ToList();
                foreach (var electivePosition in electivePositions)
                {
                    if (!politicalPartyElectivePositions.Contains(electivePosition.Id)) return new ElectionErrorDto
                    {
                        MissingElectivePosition = _mapper.Map<ElectivePositionDto>(electivePosition),
                        PoliticalParty = _mapper.Map<PoliticalPartyDto>(political)
                    };
                }
            }
            return null;
        } 
    }
}
