using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteSphereApp.Core.Application.Commons.Error
{
    public static class PoliticalLeaderAssignmentError
    {
        public static BaseError OnlyPoliticalLeaderAllowed => new BaseError("OnlyPoliticalLeaderAllowed", "The user is not political leader rol. Please contact your administrator.");
        public static BaseError PLAAlreadyAssigned => new BaseError("PLAAlreadyAssigned", "The Political leader is already related with a political party.");
    }
}
