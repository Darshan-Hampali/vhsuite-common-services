using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Etmf.Services.Handlers.Keycloak
{
    public class UserGroupRemoveInputDto
    {
        [Required(ErrorMessage = "User email is required.")]
        public required string UserEmail { get; set; }

        [Required(ErrorMessage = "Group name is required.")]
        public required string GroupName { get; set; }
    }
}
