using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.Citizen;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Core.Application.Interfaces
{
    public interface ICitizenService : IBaseService<CitizenDto, Citizen>
    {
        Task<Result<CitizenDto>> GetByDni(string dni);

    }
}
