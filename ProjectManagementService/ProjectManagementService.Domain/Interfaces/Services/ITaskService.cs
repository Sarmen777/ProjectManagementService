using ProjectManagementService.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainTaskStatus = ProjectManagementService.Domain.EnumModels.TaskStatus;


namespace ProjectManagementService.Domain.Interfaces.Services
{
    public interface ITaskService : IService<TaskItem>
    {
        Task<IEnumerable<TaskItem>> GetTasksByProjectIdAsync(int projectId);
        Task<IEnumerable<TaskItem>> GetTasksByUserIdAsync(int userId);
        Task<IEnumerable<TaskItem>> GetFilteredTasksAsync(int projectId, string? status, int? assignedUserId);

        Task<(IEnumerable<TaskItem> Tasks, int TotalCount)> GetPagedTasksAsync(
            int projectId, int page, int pageSize, string? status = null, int? assignedUserId = null);


        Task UpdateTaskStatusAsync(int taskId, DomainTaskStatus newStatus);
    }
}
