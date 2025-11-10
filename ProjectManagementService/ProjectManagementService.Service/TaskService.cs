using ProjectManagementService.Domain.DomainModels;
using ProjectManagementService.Domain.Interfaces.Repositores;
using ProjectManagementService.Domain.Interfaces.Services;
using Shared.Messaging.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainTaskStatus = ProjectManagementService.Domain.EnumModels.TaskStatus;


namespace ProjectManagementService.Service
{
    public class TaskService : Service<TaskItem>, ITaskService
    {
        private readonly ITaskRepository _repository;
        private readonly IProjectMemberRepository _projectMemberRepository;
        private readonly IRMQService _rmqService;
        private readonly AuditLogClient _auditLogClient;

        public TaskService(
            ITaskRepository repository,
            IProjectMemberRepository projectMemberRepository,
            IRMQService rmqService,
            AuditLogClient auditLogClient)
            : base(repository)
        {
            _repository = repository;
            _projectMemberRepository = projectMemberRepository;
            _rmqService = rmqService;
            _auditLogClient = auditLogClient;
        }

        public async Task<IEnumerable<TaskItem>> GetTasksByProjectIdAsync(int projectId)
        {
            return await _repository.GetTasksByProjectIdAsync(projectId);
        }

        public async Task<IEnumerable<TaskItem>> GetTasksByUserIdAsync(int userId)
        {
            return await _repository.GetTasksByUserIdAsync(userId);
        }

        public async Task<IEnumerable<TaskItem>> GetFilteredTasksAsync(int projectId, string? status, int? assignedUserId)
        {
            return await _repository.GetFilteredTasksAsync(projectId, status, assignedUserId);
        }

        public async Task<(IEnumerable<TaskItem> Tasks, int TotalCount)> GetPagedTasksAsync(
            int projectId, int page, int pageSize, string? status = null, int? assignedUserId = null)
        {
            return await _repository.GetPagedTasksAsync(projectId, page, pageSize, status, assignedUserId);
        }

        public override async Task<TaskItem> CreateAsync(TaskItem entity)
        {
            if (entity.AssignedUserId == null)
                throw new ArgumentException("AssignedUserId is required for creating a task.");

            bool isMember = await _projectMemberRepository
                .IsUserInProjectAsync(entity.ProjectId, entity.AssignedUserId);

            if (!isMember)
                throw new UnauthorizedAccessException(
                    $"User {entity.AssignedUserId} is not a member of project {entity.ProjectId}."
                );

            var created = await base.CreateAsync(entity);

            await _auditLogClient.LogAsync(
                userId: created.AssignedUserId,
                action: "Created Task",
                entityType: "TaskItem",
                entityId: created.Id,
                details: $"Task '{created.Title}' (ID: {created.Id}) was created in project {created.ProjectId}"
            );

            var message = new
            {
                UserId = created.AssignedUserId,
                TaskId = created.Id,
                Title = created.Title,
                ProjectId = created.ProjectId,
                Message = $"You have been assigned to task '{created.Title}'"
            };

            _rmqService.Publish("notifications.exchange", "task.assigned", message);

            return created;
        }

        public async Task UpdateTaskStatusAsync(int taskId, DomainTaskStatus newStatus)
        {
            var task = await _repository.GetByIdAsync(taskId);
            if (task == null)
                throw new Exception($"Task with ID {taskId} not found.");

            var oldStatus = task.Status;
            task.Status = newStatus;
            await _repository.UpdateAsync(task);

            await _auditLogClient.LogAsync(
                userId: task.AssignedUserId,
                action: "Updated Task Status",
                entityType: "TaskItem",
                entityId: task.Id,
                details: $"Task '{task.Title}' (ID: {task.Id}) status changed from {oldStatus} to {newStatus}"
            );
        }
    }
}
