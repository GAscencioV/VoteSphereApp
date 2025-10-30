using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.PoliticalAllianceRelationship;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Domain.Entities;
using VoteSphereApp.Core.Domain.Interfaces;

namespace VoteSphereApp.Core.Application.Services
{
    public class PoliticalAllianceRelationshipService : BaseService<PoliticalAllianceRelationshipDto, PoliticalAllianceRelationship>, IPoliticalAllianceRelationshipService
    {
        private readonly IPoliticalAllianceRelationshipRepository _repository;
        private readonly IMapper _mapper;

        public PoliticalAllianceRelationshipService(IPoliticalAllianceRelationshipRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<Result<ICollection<PoliticalAllianceRelationshipDto>>> GetAllRelatedToId(string id)
        {
            var entityList = await _repository.GetAllRelatedToId(id);

            var dtoList = _mapper.Map<List<PoliticalAllianceRelationshipDto>>(entityList.ToList());

            return Result<ICollection<PoliticalAllianceRelationshipDto>>.Success(dtoList);
        }
    }
}
