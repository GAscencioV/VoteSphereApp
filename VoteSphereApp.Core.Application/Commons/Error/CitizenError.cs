using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteSphereApp.Core.Application.Commons.Error
{
    public class CitizenError
    {
        public static BaseError DNIAlreadyRegistered => new BaseError("DNIAlreadyRegistered", "The DNI you entered is already associated with another citizen. Please enter a different DNI.");

    }
}
