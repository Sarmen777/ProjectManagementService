using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectManagementService.Domain.EnumModels;


namespace ProjectManagementService.Domain.DomainModels
{
    public class ProjectMember
    {
        public int ProjectId { get; set; }
        public int UserId { get; set; }
        public ProjectRole Role { get; set; } = ProjectRole.Member;
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        public Project Project { get; set; }
        public User User { get; set; }
    }
}
