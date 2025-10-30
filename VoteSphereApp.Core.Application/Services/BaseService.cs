using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Error;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Domain.Commons;
using VoteSphereApp.Core.Domain.Interfaces;

namespace VoteSphereApp.Core.Application.Services
{
    public class BaseService<TDto, TEntity> : IBaseService<TDto, TEntity>
        where TDto : notnull, BaseDto
        where TEntity : notnull, AuditableBaseEntity
    {
        private readonly IBaseRepository<TEntity> _repository;
        private readonly IMapper _mapper;

        public BaseService(IBaseRepository<TEntity> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public virtual async Task<Result<TDto>> ChangeStatus(TDto dtoToChange)
        {
            var entity = _mapper.Map<TEntity>(dtoToChange);

            var isSuccessfullyDeleted = await _repository.ChangeStatus(entity, dtoToChange.Id.ToString());

            if (!isSuccessfullyDeleted) Result<TDto>.Failure(GenericError.FailedToChangeStatus);

            return Result<TDto>.Success(_mapper.Map<TDto>(entity));
        }

        public virtual async Task<Result<TDto>> Create(TDto dtoToCreate)
        {
            var entity = _mapper.Map<TEntity>(dtoToCreate);

            entity.IsActive = true;
            entity = await _repository.CreateAsync(entity);

            return Result<TDto>.Success(_mapper.Map<TDto>(entity));
        }

        public virtual async Task<Result<TDto>> Delete(TDto dtoToDelete)
        {
            var entity = _mapper.Map<TEntity>(dtoToDelete);

            var successfullyDeleted = await _repository.SoftDeleteAsync(entity, dtoToDelete.Id.ToString());

            if (!successfullyDeleted) Result<TDto>.Failure(GenericError.FailedToDelete);

            return Result<TDto>.Success(_mapper.Map<TDto>(entity));
        }

        public virtual async Task<Result<ICollection<TDto>>> GetAll()
        {
            var entityList = await _repository.GetAllAsync();

            var dtoList = _mapper.Map<List<TDto>>(entityList.ToList());

            return Result<ICollection<TDto>>.Success(dtoList);
        }

        public async Task<Result<ICollection<TDto>>> GetAllActive()
        {
            var entityList = await _repository.GetAllActiveAsync();

            var dtoList = _mapper.Map<List<TDto>>(entityList.ToList());

            return Result<ICollection<TDto>>.Success(dtoList);
        }

        public virtual async Task<Result<TDto>> GetById(string id)
        {
            var entity = await _repository.GetByIdAsync(id);

            return Result<TDto>.Success(_mapper.Map<TDto>(entity));
        }

        public virtual async Task<Result<TDto>> Update(TDto dtoToUpdate)
        {
            var entity = _mapper.Map<TEntity>(dtoToUpdate);

            var successfullyDeleted = await _repository.UpdateAsync(entity, dtoToUpdate.Id.ToString());

            if (!successfullyDeleted) Result<TDto>.Failure(GenericError.FailedToDelete);

            return Result<TDto>.Success(_mapper.Map<TDto>(entity));
        }
    }
}
