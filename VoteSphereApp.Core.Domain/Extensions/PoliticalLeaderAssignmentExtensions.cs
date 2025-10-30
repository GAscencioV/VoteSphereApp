using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Entities;

namespace VoteSphereApp.Core.Domain.Extensions
{
    public static class PoliticalLeaderAssignmentExtensions
    {
        public static bool HasValid(this ICollection<PoliticalLeaderAssignment>? collection)
        {
            bool result = false;

            foreach (var item in collection)
            {
                result = result || item.IsActive;
            }

            return result;

        }
    }
}
