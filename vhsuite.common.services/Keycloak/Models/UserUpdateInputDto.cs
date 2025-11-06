using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vhsuite.common.services.Keycloak.Models
{
    public class UserUpdateInputDto
    {
        [Required(ErrorMessage = "Email is required to identify the user.")]
        public required string Email { get; set; }

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public bool? Enabled { get; set; }
    }
}
