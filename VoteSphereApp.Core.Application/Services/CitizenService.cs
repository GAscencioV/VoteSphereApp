using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Error;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.Citizen;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Domain.Entities;
using VoteSphereApp.Core.Domain.Interfaces;

namespace VoteSphereApp.Core.Application.Services
{
    public class CitizenService : BaseService<CitizenDto, Citizen>, ICitizenService
    {
        private readonly ICitizenRepository _repository;
        private readonly IMapper _mapper;

        public CitizenService(ICitizenRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public override async Task<Result<CitizenDto>> Create(CitizenDto dtoToCreate)
        {
            var citizen = await _repository.GetByDNIAsync(dtoToCreate.DNI);

            if (citizen != null) return Result<CitizenDto>.Failure(CitizenError.DNIAlreadyRegistered);

            return await base.Create(dtoToCreate);
        }

        public async Task<Result<CitizenDto>> GetByDni(string dni)
        {
            var entity = await _repository.GetByDNIAsync(dni);

            return Result<CitizenDto>.Success(_mapper.Map<CitizenDto>(entity));
        }

        public override async Task<Result<CitizenDto>> Update(CitizenDto dtoToUpdate)
        {
            var citizen = await _repository.GetByDNIAsync(dtoToUpdate.DNI);

            if(citizen != null && citizen.Id.ToString() != dtoToUpdate.Id) return Result<CitizenDto>.Failure(CitizenError.DNIAlreadyRegistered);

            return await base.Update(dtoToUpdate);
        }
    }
}
