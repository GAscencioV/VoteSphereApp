using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Error;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.Citizen;
using VoteSphereApp.Core.Application.Dtos.Vote;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Domain.Entities;
using VoteSphereApp.Core.Domain.Interfaces;

namespace VoteSphereApp.Core.Application.Services
{
    public class VoteService : BaseService<VoteDto, Vote>, IVoteService
    {
        private readonly IVoteRepository _voteRepository;
        private readonly IMapper _mapper;
        private readonly ICitizenRepository _citizenRepository;
        private readonly IElectionRepository _electionRepository;

        public VoteService(IVoteRepository voteRepository, IMapper mapper, ICitizenRepository citizenRepository, IElectionRepository electionRepository) : base(voteRepository, mapper)
        {
            _voteRepository = voteRepository;
            _mapper = mapper;
            _citizenRepository = citizenRepository;
            _electionRepository = electionRepository;
        }

        public override async Task<Result<VoteDto>> Create(VoteDto dtoToCreate)
        {
            var entity = _mapper.Map<Vote>(dtoToCreate);

            entity = await _voteRepository.CreateWithIncludesAsync(entity, dtoToCreate.BallotsId);

            return Result<VoteDto>.Success(_mapper.Map<VoteDto>(entity));
        }
        public async Task<Result<CitizenDto>> ValidateDNI(string dni)
        {
            var activeElection = await _electionRepository.GetActiveElection();

            if (activeElection == null) return Result<CitizenDto>.Failure(VoteError.NoActiveElection);

            var citizen = await _citizenRepository.GetByDNIAsync(dni);

            if (citizen == null) return Result<CitizenDto>.Failure(VoteError.InvalidDNI);           
            if (!citizen.IsActive) return Result<CitizenDto>.Failure(VoteError.CitizenInactive);

            var vote = await _voteRepository.GetByCitizenInElection(citizen.Id, activeElection.Id);

            if (vote != null) return Result<CitizenDto>.Failure(VoteError.CitizenAlreadyVote);

            return Result<CitizenDto>.Success(_mapper.Map<CitizenDto>(citizen));
        }

        public async Task<Result<ValidateDNIImageDto>> ValidateOCR(ValidateDNIImageDto dto)
        {
            return Result<ValidateDNIImageDto>.Success(dto);
        }
    }
}
