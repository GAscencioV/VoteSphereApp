using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Domain.Enums;

namespace VoteSphereApp.Core.Domain.Extensions
{
    public static class RoleExtensions
    {
        public static string GetName(this Role role)
        {
            return role switch
            {
                Role.ADMIN => "Administrator",
                Role.POLITICAL_LEADER => "Political Leader",
                _ => "Unknown"
            };
        }
    }
}
