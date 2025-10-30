using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Error;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.PoliticalLeaderAssignment;
using VoteSphereApp.Core.Application.Dtos.User;
using VoteSphereApp.Core.Application.Helpers;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Domain.Entities;
using VoteSphereApp.Core.Domain.Enums;
using VoteSphereApp.Core.Domain.Interfaces;

namespace VoteSphereApp.Core.Application.Services
{
    public class UserService : BaseService<UserDto, User>, IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPoliticalPartyRepository _politicalPartyRepository;
        private readonly IMapper _mapper;
        public UserService(IUserRepository repository, IMapper mapper, IPoliticalPartyRepository politicalPartyRepository) : base(repository, mapper)
        {
            _userRepository = repository;
            _mapper = mapper;
            _politicalPartyRepository = politicalPartyRepository;
        }

        public async Task<Result<UserDto>> AssignPoliticalParty(PoliticalLeaderAssignmentDto leaderAssignmentDto)
        {
            var userToAssig = await _userRepository.GetByIdAsync(leaderAssignmentDto.UserId.ToString());
            if(userToAssig.Role != Role.POLITICAL_LEADER) return Result<UserDto>.Failure(PoliticalLeaderAssignmentError.OnlyPoliticalLeaderAllowed);
            if(userToAssig.PoliticalPartyId != null) return Result<UserDto>.Failure(PoliticalLeaderAssignmentError.PLAAlreadyAssigned);

            var politicalParty = await _politicalPartyRepository.GetByIdAsync(leaderAssignmentDto.PoliticalPartyId.ToString());
            if(politicalParty == null) return Result<UserDto>.Failure(GenericError.NotFound);

            userToAssig.PoliticalPartyId = leaderAssignmentDto.PoliticalPartyId;
            return await base.Update(_mapper.Map<UserDto>(userToAssig));
        }

        public override async Task<Result<UserDto>> Create(UserDto dtoToCreate)
        {
            if(string.IsNullOrWhiteSpace(dtoToCreate.UserName)) return Result<UserDto>.Failure(UserError.NotNullOrWhitespace);
            if(dtoToCreate.UserName.Contains(" ")) return Result<UserDto>.Failure(UserError.ContainWhitespace);
            var user = await _userRepository.GetByUsernameAsync(dtoToCreate.UserName);

            if (user != null) return Result<UserDto>.Failure(UserError.UsernameAlreadyTaken);

            dtoToCreate.Password = PasswordEncryptation.ComputeSha256Hash(dtoToCreate.Password);
            return await base.Create(dtoToCreate);
        }

        public async Task<Result<ICollection<UserDto>>> GetAllWithoutPoliticalParty()
        {
            var entityList = await _userRepository.GetAllWithoutPoliticalPartyAsync();

            var dtoList = _mapper.Map<List<UserDto>>(entityList.ToList());

            return Result<ICollection<UserDto>>.Success(dtoList);
        }

        public async Task<Result<ICollection<UserDto>>> GetAllWithPoliticalParty()
        {
            var entityList = await _userRepository.GetAllWithPoliticalPartyAsync();

            var dtoList = _mapper.Map<List<UserDto>>(entityList.ToList());

            return Result<ICollection<UserDto>>.Success(dtoList);
        }

        public async Task<Result<UserDto>> UnassignPoliticalParty(UserDto userDto)
        {
            userDto.PoliticalPartyId = null;

            return await base.Update(userDto);
        }

        public override async Task<Result<UserDto>> Update(UserDto dtoToUpdate)
        {
            if (string.IsNullOrWhiteSpace(dtoToUpdate.UserName)) return Result<UserDto>.Failure(UserError.NotNullOrWhitespace);
            if (dtoToUpdate.UserName.Contains(" ")) return Result<UserDto>.Failure(UserError.ContainWhitespace);

            var possibleUser = await _userRepository.GetByUsernameAsync(dtoToUpdate.UserName);
            if (possibleUser != null && possibleUser.Id.ToString() != dtoToUpdate.Id) return Result<UserDto>.Failure(UserError.UsernameAlreadyTaken);

            var user = await _userRepository.GetByIdAsync(dtoToUpdate.Id);
            dtoToUpdate.Password = dtoToUpdate.Password != null ? PasswordEncryptation.ComputeSha256Hash(dtoToUpdate.Password) : user.Password;
            return await base.Update(dtoToUpdate);
        }
    }
}
