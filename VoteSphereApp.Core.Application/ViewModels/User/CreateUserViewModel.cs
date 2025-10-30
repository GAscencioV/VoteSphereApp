using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoteSphereApp.Core.Application.Dtos.PoliticalParty;
using VoteSphereApp.Core.Domain.Enums;

namespace VoteSphereApp.Core.Application.ViewModels.User
{
    public class CreateUserViewModel
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        [DataType(DataType.Text)]
        public required string Name { get; set; }
        [Required(ErrorMessage = "Last Name is required.")]
        [DataType(DataType.Text)]
        public required string LastName { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [DataType(DataType.EmailAddress)]
        public required string Email { get; set; }
        [Required(ErrorMessage = "UsenName is required.")]
        [DataType(DataType.Text)]
        public required string UserName { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public required string Password { get; set; }
        [Required(ErrorMessage = "Confirm Password is required.")]
        [Compare(nameof(Password), ErrorMessage ="Password and Confirm Password does not match.")]
        [DataType(DataType.Password)]
        public required string ConfirmPassword { get; set; }
        [Required(ErrorMessage = "Role is required.")]
        public required Role Role { get; set; }
        public string? PoliticalPartyId { get; set; }
    }
}
