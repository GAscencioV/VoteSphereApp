using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoteSphereApp.Core.Application.ViewModels.ElectivePosition
{
    public class SaveElectivePositionViewModel
    {
        public string? Id { get; set; }
        public bool IsActive { get; set; } = true;
        [Required(ErrorMessage = "Name is required")]
        [DataType(DataType.Text)]
        public string Name { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [DataType(DataType.Text)]
        public string Description { get; set; }
    }
}
