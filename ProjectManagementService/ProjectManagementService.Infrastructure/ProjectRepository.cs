using Microsoft.EntityFrameworkCore;
using ProjectManagementService.Domain.DomainModels;
using ProjectManagementService.Domain.EnumModels;
using ProjectManagementService.Domain.Interfaces.Repositores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementService.Infrastructure
{
    public class ProjectRepository : Repository<Project>, IProjectRepository
    {
        public ProjectRepository(ProjectDbContext context) : base(context) { }

        public async Task<IEnumerable<Project>> GetProjectsByUserIdAsync(int userId)
        {
            return await _context.Projects
                .Include(p => p.Members)
                .ThenInclude(pm => pm.User)
                .Where(p => p.OwnerId == userId || p.Members.Any(m => m.UserId == userId))
                .ToListAsync();
        }

        public async Task<Project?> GetProjectWithMembersAsync(int projectId)
        {
            return await _context.Projects
                .Include(p => p.Members)
                .ThenInclude(pm => pm.User)
                .FirstOrDefaultAsync(p => p.Id == projectId);
        }

        public async Task<Project?> GetProjectWithTasksAsync(int projectId)
        {
            return await _context.Projects
                .Include(p => p.Tasks)
                .FirstOrDefaultAsync(p => p.Id == projectId);
        }

        public async Task<Project> CreateProjectWithOwnerAsync(Project project, int ownerId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                project.OwnerId = ownerId;
                _context.Projects.Add(project);
                await _context.SaveChangesAsync();

                var ownerMember = new ProjectMember
                {
                    ProjectId = project.Id,
                    UserId = ownerId,
                    Role = ProjectRole.Owner
                };

                _context.ProjectMembers.Add(ownerMember);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return project;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task RemoveMemberAsync(int projectId, int userId)
        {
            var member = await _context.ProjectMembers
                .FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);

            if (member == null)
                throw new KeyNotFoundException("Project member not found.");

            _context.ProjectMembers.Remove(member);
            await _context.SaveChangesAsync();
        }
    }
}
