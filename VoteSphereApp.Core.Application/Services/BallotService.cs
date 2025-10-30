using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.Ballot;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Domain.Entities;
using VoteSphereApp.Core.Domain.Interfaces;

namespace VoteSphereApp.Core.Application.Services
{
    public class BallotService : BaseService<BallotDto, Ballot>, IBallotService
    {
        private readonly IBallotRepository _ballotRepository;
        private readonly IMapper _mapper;

        public BallotService(IBallotRepository ballotRepository, IMapper mapper) : base(ballotRepository, mapper)
        {
            _ballotRepository = ballotRepository;
            _mapper = mapper;
        }

        public async Task<Result<ICollection<BallotDto>>> GetAllByPoliticalPartyId(string id)
        {
            var entityList = await _ballotRepository.GetAllByPoliticalPartyIdAsync(id);

            var dtoList = _mapper.Map<List<BallotDto>>(entityList.ToList());

            return Result<ICollection<BallotDto>>.Success(dtoList);
        }
    }
}
