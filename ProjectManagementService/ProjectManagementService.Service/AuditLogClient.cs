using Microsoft.Extensions.Configuration;
using ProjectManagementService.Shared.DTO_s.AuditLog.DTO_s;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementService.Service
{
    public class AuditLogClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public AuditLogClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _baseUrl = configuration["AuditLogService:BaseUrl"]
                       ?? "http://localhost:5002"; 
        }

        public async Task<bool> SendLogAsync(AuditLogCreateDto dto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/api/auditlogs", dto);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> LogAsync(
           int userId,
           string action,
           string entityType,
           int? entityId = null,
           string? details = null)
        {
            var dto = new AuditLogCreateDto
            {
                UserId = userId,
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                Details = details
            };

            return await SendLogAsync(dto);
        }
    }
}
