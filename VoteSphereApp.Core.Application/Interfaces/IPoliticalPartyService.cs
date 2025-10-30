using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Core.Application.Interfaces
{
    public interface IPoliticalPartyService : IBaseService<PoliticalPartyDto, PoliticalParty>
    {
    }
}
