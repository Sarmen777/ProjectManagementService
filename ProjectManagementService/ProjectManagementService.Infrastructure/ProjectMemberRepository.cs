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
    public class ProjectMemberRepository : Repository<ProjectMember>, IProjectMemberRepository
    {
        public ProjectMemberRepository(ProjectDbContext context) : base(context) { }

        public async Task<IEnumerable<ProjectMember>> GetMembersByProjectIdAsync(int projectId)
        {
            return await _context.ProjectMembers
                .Include(pm => pm.User)
                .Where(pm => pm.ProjectId == projectId)
                .ToListAsync();
        }

        public async Task<ProjectMember?> GetMemberAsync(int projectId, int userId)
        {
            return await _context.ProjectMembers
                .FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);
        }

        public async Task<bool> IsUserInProjectAsync(int projectId, int userId)
        {
            return await _context.ProjectMembers
                .AnyAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);
        }

        public async Task AddMemberAsync(int projectId, int userId, ProjectRole role)
        {
            bool exists = await _context.ProjectMembers
                .AnyAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);

            if (exists)
                throw new InvalidOperationException("User is already a member of this project.");

            var member = new ProjectMember
            {
                ProjectId = projectId,
                UserId = userId,
                Role = role
            };

            _context.ProjectMembers.Add(member);
            await _context.SaveChangesAsync();
        }
        public async Task RemoveMemberAsync(int projectId, int userId)
        {
            var member = await _context.ProjectMembers
                .FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);

            if (member == null)
                throw new InvalidOperationException("User is not a member of this project.");

            _context.ProjectMembers.Remove(member);
            await _context.SaveChangesAsync();
        }
    }

}
