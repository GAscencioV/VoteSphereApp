using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.Election;

namespace VoteSphereApp.Core.Application.Commons.Error
{
    public static class ElectionError
    {
        public static BaseError NoActiveElectivePosition => new BaseError("NoActiveElectivePosition", "There isn't any active elective position.");
        public static BaseError NotEnoughPoliticalPartiesActive => new BaseError("NotEnoughPoliticalPartiesActive", "There aren't enough active political parties.");
        public static BaseError PoliticalPartyMissingElectivePosition(ElectionErrorDto errorDto) => new BaseError("PoliticalPartyMissingElectivePosition", $"The political party {errorDto.PoliticalParty.Name} - {errorDto.PoliticalParty.Acronym} is missing candidate for the elective positions {errorDto.MissingElectivePosition.Name}. Ensure that all active political parties occupe all elective positions.");
    }
}
