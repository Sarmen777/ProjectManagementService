using AuditLogService.Domain;
using AuditLogService.Domain.Interfaces;

namespace AuditLogService.Service
{
    public class AuditLogServicee : IAuditLogService
    {
        private readonly IAuditLogRepository _repository;

        public AuditLogServicee(IAuditLogRepository repository)
        {
            _repository = repository;
        }

        public async Task AddAsync(AuditLog log)
        {
            await _repository.AddAsync(log);
        }

        public async Task<IEnumerable<AuditLog>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
