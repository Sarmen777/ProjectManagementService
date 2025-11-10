using AuditLogService.Domain;
using AuditLogService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditLogService.Infrastructure
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly AuditDbContext _context;

        public AuditLogRepository(AuditDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(AuditLog log)
        {
            await _context.AuditLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetAllAsync()
        {
            return await _context.AuditLogs.AsNoTracking()
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();
        }
    }
}
