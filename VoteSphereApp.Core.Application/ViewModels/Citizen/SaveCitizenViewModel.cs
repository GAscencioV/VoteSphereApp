using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteSphereApp.Core.Application.ViewModels.Citizen
{
    public class SaveCitizenViewModel
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; } = true;
        [Required(ErrorMessage = "Name is required")]
        [DataType(DataType.Text)]
        public string Name { get; set; }
        [Required(ErrorMessage = "Lastname is required")]
        [DataType(DataType.Text)]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [DataType(DataType.Text)]
        public string Email { get; set; }
        [Required(ErrorMessage = "DNI is required")]
        [DataType(DataType.Text)]
        public string DNI { get; set; }
    }
}
