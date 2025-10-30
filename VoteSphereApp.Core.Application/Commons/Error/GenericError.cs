using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteSphereApp.Core.Application.Commons.Error
{
    public static class GenericError
    {
        public static BaseError FailedToDelete => new BaseError("FailedToDelete", "We failed to delete the entity.");
        public static BaseError FailedToUpdate => new BaseError("FailedToUpdate", "We failed to update the entity.");
        public static BaseError FailedToChangeStatus => new BaseError("FailedToChangeStatus", "We failed to change status of the entity.");
        public static BaseError NotFound => new BaseError("NotFound", "Entity with Id provided not found.");
    }
}
