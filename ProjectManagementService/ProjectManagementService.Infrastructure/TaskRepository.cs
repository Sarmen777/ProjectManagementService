using Microsoft.EntityFrameworkCore;
using ProjectManagementService.Domain.DomainModels;
using ProjectManagementService.Domain.Interfaces.Repositores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainTaskStatus = ProjectManagementService.Domain.EnumModels.TaskStatus;


namespace ProjectManagementService.Infrastructure
{
    public class TaskRepository : Repository<TaskItem>, ITaskRepository
    {
        public TaskRepository(ProjectDbContext context) : base(context) { }

        public async Task<IEnumerable<TaskItem>> GetTasksByProjectIdAsync(int projectId)
        {
            return await _context.Tasks
                .Where(t => t.ProjectId == projectId)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetTasksByUserIdAsync(int userId)
        {
            return await _context.Tasks
                .Where(t => t.AssignedUserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetFilteredTasksAsync(
            int projectId,
            string? status = null,
            int? assignedUserId = null)
        {
            var query = _context.Tasks.AsQueryable()
                .Where(t => t.ProjectId == projectId);

            if (!string.IsNullOrWhiteSpace(status) &&
                Enum.TryParse<DomainTaskStatus>(status, true, out var parsedStatus))
            {
                query = query.Where(t => t.Status == parsedStatus);
            }

            if (assignedUserId.HasValue)
                query = query.Where(t => t.AssignedUserId == assignedUserId);

            return await query.ToListAsync();
        }

        public async Task<(IEnumerable<TaskItem> Tasks, int TotalCount)> GetPagedTasksAsync(
            int projectId,
            int page,
            int pageSize,
            string? status = null,
            int? assignedUserId = null)
        {
            var query = _context.Tasks.AsQueryable()
                .Where(t => t.ProjectId == projectId);

            if (!string.IsNullOrWhiteSpace(status) &&
                Enum.TryParse<DomainTaskStatus>(status, true, out var parsedStatus))
            {
                query = query.Where(t => t.Status == parsedStatus);
            }

            if (assignedUserId.HasValue)
                query = query.Where(t => t.AssignedUserId == assignedUserId);

            var totalCount = await query.CountAsync();

            var tasks = await query
                .OrderByDescending(t => t.DueDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (tasks, totalCount);
        }
    }
}
