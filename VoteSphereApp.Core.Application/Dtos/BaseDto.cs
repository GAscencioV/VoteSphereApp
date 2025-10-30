using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteSphereApp.Core.Application.Dtos
{
    public class BaseDto
    {
        public string Id { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
