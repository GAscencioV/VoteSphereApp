using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.Citizen;

namespace VoteSphereApp.Core.Application.Dtos.Vote
{
    public class ValidateDNIImageDto
    {
        public string? Id { get; set; }
        public required CitizenDto Citizen { get; set; }
        public string DNIImage { get; set; }
    }
}
