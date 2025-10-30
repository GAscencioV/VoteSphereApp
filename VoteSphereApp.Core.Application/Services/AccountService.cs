using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Error;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.Account;
using VoteSphereApp.Core.Application.Dtos.User;
using VoteSphereApp.Core.Application.Helpers;
using VoteSphereApp.Core.Application.Interfaces;
using VoteSphereApp.Core.Domain.Enums;
using VoteSphereApp.Core.Domain.Extensions;
using VoteSphereApp.Core.Domain.Interfaces;

namespace VoteSphereApp.Core.Application.Services
{
    public class AccountService : IAccountService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public AccountService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto)
        {
            var user = await _userRepository.GetByUsernameAsync(loginDto.UserName);

            if (user == null) return Result<UserDto>.Failure(LoginError.InvalidCredentials);

            string dtoPasswordEncrypted = PasswordEncryptation.ComputeSha256Hash(loginDto.Password);

            if (dtoPasswordEncrypted != user.Password) return Result<UserDto>.Failure(LoginError.InvalidCredentials);

            if (!user.IsActive) return Result<UserDto>.Failure(LoginError.UserInactive);

            if (user.Role == Role.POLITICAL_LEADER && user.PoliticalPartyId == null) return Result<UserDto>.Failure(LoginError.PoliticalLeaderWithoutParty);
                                                      
            return Result<UserDto>.Success(_mapper.Map<UserDto>(user));
        }
    }
}
