using VoteSphereApp.Core.Application.Commons.Result;

namespace VoteSphereApp.Core.Application.Interfaces
{
    public interface IBaseService<TDto, TEntity> 
        where TDto : class
        where TEntity : class
    {
        Task<Result<ICollection<TDto>>> GetAll();
        Task<Result<ICollection<TDto>>> GetAllActive();
        Task<Result<TDto>> GetById(string id);
        Task<Result<TDto>> Create(TDto dtoToCreate);
        Task<Result<TDto>> Update(TDto dtoToUpdate);
        Task<Result<TDto>> Delete(TDto dtoToDelete);
        Task<Result<TDto>> ChangeStatus(TDto dtoToChange);
    }
}
