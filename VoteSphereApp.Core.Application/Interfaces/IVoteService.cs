using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.Citizen;
using VoteSphereApp.Core.Application.Dtos.Vote;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Core.Application.Interfaces
{
    public interface IVoteService : IBaseService<VoteDto, Vote>
    {
        Task<Result<CitizenDto>> ValidateDNI(string dni);
        Task<Result<ValidateDNIImageDto>> ValidateOCR(ValidateDNIImageDto dto);
    }
}
