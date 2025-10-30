using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Commons.Result;
using VoteSphereApp.Core.Application.Dtos.Account;
using VoteSphereApp.Core.Application.Dtos.User;

namespace VoteSphereApp.Core.Application.Interfaces
{
    public interface IAccountService
    {
        Task<Result<UserDto>> LoginAsync(LoginDto loginDto);
    }
}
