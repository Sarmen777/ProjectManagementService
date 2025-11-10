using ProjectManagementService.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementService.Domain.Interfaces.Repositores
{
    public interface IProjectRepository : IRepository<Project>
    {
        Task<IEnumerable<Project>> GetProjectsByUserIdAsync(int userId);
        Task<Project?> GetProjectWithMembersAsync(int projectId);
        Task<Project?> GetProjectWithTasksAsync(int projectId);
        Task<Project> CreateProjectWithOwnerAsync(Project project, int ownerId);
    }
}
