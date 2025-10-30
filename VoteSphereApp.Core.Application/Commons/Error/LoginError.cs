using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteSphereApp.Core.Application.Commons.Error
{
    public static class LoginError
    {
        public static BaseError InvalidCredentials => new BaseError("InvalidCredential", "The credentials you entered are incorrect. Please verify and try again.");
        public static BaseError UserInactive => new BaseError("UserInactive", "Your account is currently inactive. Please contact the administrator for assistance.");
        public static BaseError PoliticalLeaderWithoutParty => new BaseError("PoliticalLeaderNoParty", "You must be associated with a political party to log in. Please contact the administrator for assistance.");
    }
}
