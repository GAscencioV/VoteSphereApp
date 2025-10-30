using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteSphereApp.Core.Application.Commons.Error
{
    public static class UserError
    {
        public static BaseError UsernameAlreadyTaken => new BaseError("UsernameAlreadyTaken", "The username you entered is already associated with another account. Please choose a different username.");
        public static BaseError NotNullOrWhitespace => new BaseError("NotNullOrWhitespace", "The username cannot be null or white space.");
        public static BaseError ContainWhitespace => new BaseError("ContainWhitespace", "The username cannot contain white space \" \".");
    }
}
