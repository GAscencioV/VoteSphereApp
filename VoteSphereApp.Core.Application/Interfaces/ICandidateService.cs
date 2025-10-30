using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.Candidate;
using VoteSphereApp.Core.Application.Dtos.ElectivePositionAssignment;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Core.Application.Interfaces
{
    public interface ICandidateService : IBaseService<CandidateDto, Candidate>
    {
        Task<Result<ICollection<CandidateDto>>> GetAllWithPosition();
        Task<Result<ICollection<CandidateDto>>> GetAllWithoutPosition();
        Task<Result<ICollection<CandidateDto>>> GetAllByPoliticalPartyId(string id); 
        Task<Result<CandidateDto>> Assign(ElectivePositionAssignmentDto electivePositionAssignmentDto);
        Task<Result<CandidateDto>> Unassign(CandidateDto candidateDto);
    }
}
