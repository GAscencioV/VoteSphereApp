using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.Election;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Core.Application.Interfaces
{
    public interface IElectionService : IBaseService<ElectionDto, Election>
    {
        Task<Result<ElectionDto>> GetActiveElection();
    }
}
