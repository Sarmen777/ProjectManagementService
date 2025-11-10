using ProjectManagementService.Domain.EnumModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementService.Shared.DTO_s.ProjectMember.DTO_s
{
    public class ProjectMemberCreateDto
    {
        public int UserId { get; set; }
        public ProjectRole Role { get; set; } = ProjectRole.Member;
    }
}
