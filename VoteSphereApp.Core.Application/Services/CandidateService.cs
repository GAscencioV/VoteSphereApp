using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Error;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.Candidate;
using VoteSphereApp.Core.Application.Dtos.ElectivePositionAssignment;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Domain.Entities;
using VoteSphereApp.Core.Domain.Interfaces;

namespace VoteSphereApp.Core.Application.Services
{
    public class CandidateService : BaseService<CandidateDto, Candidate>, ICandidateService
    {
        private readonly ICandidateRepository _candidateRepository;
        private readonly IElectivePositionRepository _electivePositionRepository;
        private readonly IMapper _mapper;

        public CandidateService(ICandidateRepository repository, IMapper mapper, IElectivePositionRepository electivePositionRepository) : base(repository, mapper)
        {
            _candidateRepository = repository;
            _mapper = mapper;
            _electivePositionRepository = electivePositionRepository;
        }

        public async Task<Result<CandidateDto>> Assign(ElectivePositionAssignmentDto electivePositionAssignmentDto)
        {
            var candidate = await _candidateRepository.GetByIdAsync(electivePositionAssignmentDto.CandidateId);
            if (candidate == null) return Result<CandidateDto>.Failure(GenericError.NotFound);

            var electivePosition = await _electivePositionRepository.GetByIdAsync(electivePositionAssignmentDto.ElectivePositionId);
            if (candidate == null) return Result<CandidateDto>.Failure(GenericError.NotFound);

            candidate.ElectivePositionId = electivePosition.Id;

            var candidateDto = _mapper.Map<CandidateDto>(candidate);

            return await base.Update(candidateDto);
        }

        public async Task<Result<ICollection<CandidateDto>>> GetAllByPoliticalPartyId(string id)
        {
            var entityList = await _candidateRepository.GetAllByPoliticalPartyId(id);

            var dtoList = _mapper.Map<List<CandidateDto>>(entityList.ToList());

            return Result<ICollection<CandidateDto>>.Success(dtoList);
        }

        public async Task<Result<ICollection<CandidateDto>>> GetAllWithoutPosition()
        {
            var entityList = await _candidateRepository.GetAllActiveWithoutPositionAsync();

            var dtoList = _mapper.Map<List<CandidateDto>>(entityList.ToList());

            return Result<ICollection<CandidateDto>>.Success(dtoList);
        }

        public async Task<Result<ICollection<CandidateDto>>> GetAllWithPosition()
        {
            var entityList = await _candidateRepository.GetAllActiveWithPositionAsync();

            var dtoList = _mapper.Map<List<CandidateDto>>(entityList.ToList());

            return Result<ICollection<CandidateDto>>.Success(dtoList);
        }

        public async Task<Result<CandidateDto>> Unassign(CandidateDto candidateDto)
        {
            candidateDto.ElectivePositionId = null;

            return await base.Update(candidateDto);
        }
    }
}
