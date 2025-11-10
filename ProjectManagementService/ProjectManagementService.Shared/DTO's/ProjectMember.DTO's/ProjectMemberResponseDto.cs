using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementService.Shared.DTO_s.ProjectMember.DTO_s
{
    public class ProjectMemberResponseDto
    {
        public int ProjectId { get; set; }
        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
        public DateTime AddedAt { get; set; }
    }
}
