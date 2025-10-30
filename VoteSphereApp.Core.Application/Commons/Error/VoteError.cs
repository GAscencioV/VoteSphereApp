using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteSphereApp.Core.Application.Commons.Error
{
    public static class VoteError
    {
        public static BaseError InvalidDNI => new BaseError("InvalidDNI", "No citizen found with the provided ID number. Please verify your information.");
        public static BaseError CitizenInactive => new BaseError("CitizenInactive", "Your status is currently inactive. You are not allowed to vote.");
        public static BaseError CitizenAlreadyVote => new BaseError("CitizenAlreadyVote", "You have already exercised your right to vote in this election.");
        public static BaseError NoActiveElection => new BaseError("NoActiveElection", "There is no ongoing election process at this time.");
        //public static BaseError InvalidDNI => new BaseError("InvalidDNI", "");
    }
}
