using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementService.Domain.DomainModels;
using ProjectManagementService.Domain.Interfaces.Services;
using ProjectManagementService.Shared.DTO_s.Task.DTO_s;
using DomainTaskStatus = ProjectManagementService.Domain.EnumModels.TaskStatus;

namespace ProjectManagementService.PL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly IMapper _mapper;

        public TasksController(ITaskService taskService, IMapper mapper)
        {
            _taskService = taskService;
            _mapper = mapper;
        }

        [HttpGet("project/{projectId}")]
        public async Task<IActionResult> GetTasksByProject(
            int projectId,
            [FromQuery] string? status = null,
            [FromQuery] int? assignedUserId = null)
        {
            var tasks = await _taskService.GetFilteredTasksAsync(projectId, status, assignedUserId);
            var result = _mapper.Map<IEnumerable<TaskResponseDto>>(tasks);
            return Ok(result);
        }

        [HttpGet("project/{projectId}/paged")]
        public async Task<IActionResult> GetPagedTasks(
            int projectId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? status = null,
            [FromQuery] int? assignedUserId = null)
        {
            var (tasks, totalCount) = await _taskService.GetPagedTasksAsync(projectId, page, pageSize, status, assignedUserId);
            var result = _mapper.Map<IEnumerable<TaskResponseDto>>(tasks);

            return Ok(new
            {
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Tasks = result
            });
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetTasksByUser(int userId)
        {
            var tasks = await _taskService.GetTasksByUserIdAsync(userId);
            var result = _mapper.Map<IEnumerable<TaskResponseDto>>(tasks);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _taskService.GetByIdAsync(id);
            if (task == null)
                return NotFound(new { message = $"Task with ID {id} not found" });

            var result = _mapper.Map<TaskResponseDto>(task);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TaskCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var task = _mapper.Map<TaskItem>(dto);
            var created = await _taskService.CreateAsync(task);
            var result = _mapper.Map<TaskResponseDto>(created);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TaskUpdateDto dto)
        {
            var existing = await _taskService.GetByIdAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Task with ID {id} not found" });

            _mapper.Map(dto, existing);
            await _taskService.UpdateAsync(existing);

            var result = _mapper.Map<TaskResponseDto>(existing);
            return Ok(result);
        }

        [HttpPut("{taskId}/status")]
        public async Task<IActionResult> UpdateStatus(int taskId, [FromQuery] DomainTaskStatus newStatus)
        {
            await _taskService.UpdateTaskStatusAsync(taskId, newStatus);
            return Ok(new { message = $"Task {taskId} status updated to {newStatus}" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _taskService.GetByIdAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Task with ID {id} not found" });

            await _taskService.DeleteAsync(id);
            return Ok(new { message = $"Task {id} deleted" });
        }
    }
}
