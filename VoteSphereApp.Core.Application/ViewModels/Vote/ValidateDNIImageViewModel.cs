using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.ViewModels.Citizen;

namespace VoteSphereApp.Core.Application.ViewModels.Vote
{
    public class ValidateDNIImageViewModel
    {
        public string? Id { get; set; }
        public required CitizenViewModel Citizen { get; set; }
        [Required(ErrorMessage = "Must to upload the DNI image.")]
        [DataType(DataType.Upload)]
        public IFormFile DNIImage { get; set; }
    }
}
