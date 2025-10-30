using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using VoteSphereApp.Core.Application.Commons.Error;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Domain.Entities;
using VoteSphereApp.Core.Domain.Interfaces;

namespace VoteSphereApp.Core.Application.Services
{
    public class PoliticalPartyService : BaseService<PoliticalPartyDto, PoliticalParty>, IPoliticalPartyService
    {
        private readonly IPoliticalPartyRepository _repository;

        public PoliticalPartyService(IPoliticalPartyRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _repository = repository;
        }

        public override async Task<Result<PoliticalPartyDto>> Create(PoliticalPartyDto dtoToCreate)
        {
            var politicalParty = await _repository.GetByAcronymAsync(dtoToCreate.Acronym);

            if (politicalParty != null) return Result<PoliticalPartyDto>.Failure(PoliticalPartyError.AcronymAlreadyRegistered);

            dtoToCreate.Acronym = dtoToCreate.Acronym.ToUpper();
            return await base.Create(dtoToCreate);
        }

        public override async Task<Result<PoliticalPartyDto>> Update(PoliticalPartyDto dtoToUpdate)
        {
            var politicalParty = await _repository.GetByAcronymAsync(dtoToUpdate.Acronym);

            if (politicalParty != null && politicalParty.Id.ToString() != dtoToUpdate.Id) return Result<PoliticalPartyDto>.Failure(PoliticalPartyError.AcronymAlreadyRegistered);
            return await base.Update(dtoToUpdate);
        }
    }
}
