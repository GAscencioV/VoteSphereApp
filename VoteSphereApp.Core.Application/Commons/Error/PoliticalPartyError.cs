using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteSphereApp.Core.Application.Commons.Error
{
    public class PoliticalPartyError
    {
        public static BaseError AcronymAlreadyRegistered => new BaseError("AcronymAlreadyRegistered", "The Acronym you entered is already associated with another political party. Please enter a different Acronym.");

    }
}
