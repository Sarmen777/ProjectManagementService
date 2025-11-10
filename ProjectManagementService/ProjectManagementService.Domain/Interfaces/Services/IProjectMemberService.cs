using ProjectManagementService.Domain.DomainModels;
using ProjectManagementService.Domain.EnumModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementService.Domain.Interfaces.Services
{
    public interface IProjectMemberService : IService<ProjectMember>
    {
        Task<IEnumerable<ProjectMember>> GetMembersByProjectIdAsync(int projectId);
        Task<ProjectMember?> GetMemberAsync(int projectId, int userId);
        Task<bool> IsUserInProjectAsync(int projectId, int userId);
        Task AddMemberAsync(int projectId, int userId, ProjectRole role);
        Task RemoveMemberAsync(int projectId, int userId);
    }
}
