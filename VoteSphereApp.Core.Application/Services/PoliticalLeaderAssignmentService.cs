using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Error;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.PoliticalLeaderAssignment;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Domain.Entities;
using VoteSphereApp.Core.Domain.Interfaces;

namespace VoteSphereApp.Core.Application.Services
{
    public class PoliticalLeaderAssignmentService : BaseService<PoliticalLeaderAssignmentDto, PoliticalLeaderAssignment>, IPoliticalLeaderAssignmentService
    {
        private readonly IPoliticalLeaderAssignmentRepository _repository;
        private readonly IMapper _mapper;

        public PoliticalLeaderAssignmentService(IPoliticalLeaderAssignmentRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public override async Task<Result<PoliticalLeaderAssignmentDto>> Create(PoliticalLeaderAssignmentDto dtoToCreate)
        {
            var relationship = await _repository.GetByRelationshipAsync(dtoToCreate.UserId, dtoToCreate.PoliticalPartyId);

            if (relationship != null ) 
            {
                if (relationship.IsActive)
                {
                    return Result<PoliticalLeaderAssignmentDto>.Failure(PoliticalLeaderAssignmentError.PLAAlreadyAssigned);
                }

                return await base.ChangeStatus(_mapper.Map<PoliticalLeaderAssignmentDto>(relationship));
            } 

            return await base.Create(dtoToCreate);
        }
    }
}
