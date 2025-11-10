using AuditLogService.Domain;
using AuditLogService.Domain.Interfaces;
using AuditLogService.Shared.Dtos;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AuditLogService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditLogsController : ControllerBase
    {
        private readonly IAuditLogService _service;
        private readonly IMapper _mapper;

        public AuditLogsController(IAuditLogService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AuditLogCreateDto dto)
        {
            var log = _mapper.Map<AuditLog>(dto);
            await _service.AddAsync(log);
            return Ok(new { message = "Audit log created successfully." });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var logs = await _service.GetAllAsync();
            var result = _mapper.Map<IEnumerable<AuditLogResponseDto>>(logs);
            return Ok(result);
        }
    }
}
