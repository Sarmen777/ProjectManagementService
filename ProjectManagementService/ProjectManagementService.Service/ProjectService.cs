using ProjectManagementService.Domain.DomainModels;
using ProjectManagementService.Domain.Interfaces.Repositores;
using ProjectManagementService.Domain.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementService.Service
{
    public class ProjectService : Service<Project>, IProjectService
    {
        private readonly IProjectRepository _repository;
        private readonly AuditLogClient _auditLogClient;

        public ProjectService(IProjectRepository repository, AuditLogClient auditLogClient)
            : base(repository)
        {
            _repository = repository;
            _auditLogClient = auditLogClient;
        }

        public async Task<IEnumerable<Project>> GetProjectsByUserIdAsync(int userId)
        {
            return await _repository.GetProjectsByUserIdAsync(userId);
        }

        public async Task<Project?> GetProjectWithMembersAsync(int projectId)
        {
            return await _repository.GetProjectWithMembersAsync(projectId);
        }

        public async Task<Project?> GetProjectWithTasksAsync(int projectId)
        {
            return await _repository.GetProjectWithTasksAsync(projectId);
        }

        public async Task<Project> CreateProjectWithOwnerAsync(Project project, int ownerId)
        {
            var created = await _repository.CreateProjectWithOwnerAsync(project, ownerId);

            await _auditLogClient.LogAsync(
                userId: ownerId,
                action: "Created Project",
                entityType: "Project",
                entityId: created.Id,
                details: $"Owner {ownerId} created project '{created.Name}' (ID: {created.Id})"
            );

            return created;
        }

        public override async Task UpdateAsync(Project entity)
        {
            await base.UpdateAsync(entity);

            await _auditLogClient.LogAsync(
                userId: 0,
                action: "Updated Project",
                entityType: "Project",
                entityId: entity.Id,
                details: $"Project '{entity.Name}' (ID: {entity.Id}) was updated"
            );
        }

        public override async Task DeleteAsync(int id)
        {
            await base.DeleteAsync(id);

            await _auditLogClient.LogAsync(
                userId: 0,
                action: "Deleted Project",
                entityType: "Project",
                entityId: id,
                details: $"Project with ID {id} was deleted"
            );
        }
    }
}
