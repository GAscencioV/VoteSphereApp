using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.ElectivePosition;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Domain.Entities;
using VoteSphereApp.Core.Domain.Interfaces;

namespace VoteSphereApp.Core.Application.Services
{
    public class ElectivePositionService : BaseService<ElectivePositionDto, ElectivePosition>, IElectivePositionService
    {
        public ElectivePositionService(IElectivePositionRepository repository, IMapper mapper) : base(repository, mapper)
        {
        }
    }
}
