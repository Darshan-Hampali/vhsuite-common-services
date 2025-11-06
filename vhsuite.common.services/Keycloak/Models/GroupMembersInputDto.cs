using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vhsuite.common.services.Keycloak.Models
{
    public class GroupMembersInputDto
    {
        [Required(ErrorMessage = "Group name is required.")]
        public required string GroupName { get; set; }

        
        public int First { get; set; } = 0;
        public int Max { get; set; } = 100; 
    }
}
