using ProjectManagementService.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementService.Domain.Interfaces.Repositores
{
    public interface ITaskRepository : IRepository<TaskItem>
    {
        Task<IEnumerable<TaskItem>> GetTasksByProjectIdAsync(int projectId);
        Task<IEnumerable<TaskItem>> GetTasksByUserIdAsync(int userId);
        Task<IEnumerable<TaskItem>> GetFilteredTasksAsync(
            int projectId,
            string? status = null,
            int? assignedUserId = null);

        Task<(IEnumerable<TaskItem> Tasks, int TotalCount)> GetPagedTasksAsync(
            int projectId,
            int page,
            int pageSize,
            string? status = null,
            int? assignedUserId = null);
    }
}
