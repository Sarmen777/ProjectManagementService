using ProjectManagementService.Domain.DomainModels;
using ProjectManagementService.Domain.EnumModels;
using ProjectManagementService.Domain.Interfaces.Repositores;
using ProjectManagementService.Domain.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementService.Service
{
    public class ProjectMemberService : Service<ProjectMember>, IProjectMemberService
    {
        private readonly IProjectMemberRepository _repository;
        private readonly AuditLogClient _auditLogClient;

        public ProjectMemberService(IProjectMemberRepository repository, AuditLogClient auditLogClient)
            : base(repository)
        {
            _repository = repository;
            _auditLogClient = auditLogClient;
        }

        public async Task<IEnumerable<ProjectMember>> GetMembersByProjectIdAsync(int projectId)
        {
            return await _repository.GetMembersByProjectIdAsync(projectId);
        }

        public async Task<ProjectMember?> GetMemberAsync(int projectId, int userId)
        {
            return await _repository.GetMemberAsync(projectId, userId);
        }

        public async Task<bool> IsUserInProjectAsync(int projectId, int userId)
        {
            return await _repository.IsUserInProjectAsync(projectId, userId);
        }

        public async Task AddMemberAsync(int projectId, int userId, ProjectRole role)
        {
            await _repository.AddMemberAsync(projectId, userId, role);

            await _auditLogClient.LogAsync(
                userId: userId,
                action: "Added Project Member",
                entityType: "ProjectMember",
                entityId: projectId,
                details: $"User {userId} added to project {projectId} as {role}"
            );
        }

        public async Task RemoveMemberAsync(int projectId, int userId)
        {
            await _repository.RemoveMemberAsync(projectId, userId);

            await _auditLogClient.LogAsync(
                userId: userId,
                action: "Removed Project Member",
                entityType: "ProjectMember",
                entityId: projectId,
                details: $"User {userId} removed from project {projectId}"
            );
        }
    }
}
