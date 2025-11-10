using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementService.Domain.DomainModels;
using ProjectManagementService.Domain.Interfaces.Services;
using ProjectManagementService.Shared.DTO_s.Project.DTO_s;
using System.Security.Claims;

namespace ProjectManagementService.PL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly IMapper _mapper;

        public ProjectsController(IProjectService projectService, IMapper mapper)
        {
            _projectService = projectService;
            _mapper = mapper;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var projects = await _projectService.GetAllAsync();
            var result = _mapper.Map<IEnumerable<ProjectResponseDto>>(projects);
            return Ok(result);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetProjectsByUser(int userId)
        {
            var projects = await _projectService.GetProjectsByUserIdAsync(userId);
            var result = _mapper.Map<IEnumerable<ProjectResponseDto>>(projects);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            if (project == null)
                return NotFound(new { message = $"Project with ID {id} not found" });

            var result = _mapper.Map<ProjectResponseDto>(project);
            return Ok(result);
        }

        [HttpGet("{id}/members")]
        public async Task<IActionResult> GetWithMembers(int id)
        {
            var project = await _projectService.GetProjectWithMembersAsync(id);
            if (project == null)
                return NotFound(new { message = $"Project with ID {id} not found" });

            var result = _mapper.Map<ProjectResponseDto>(project);
            return Ok(result);
        }

        [HttpGet("{id}/tasks")]
        public async Task<IActionResult> GetWithTasks(int id)
        {
            var project = await _projectService.GetProjectWithTasksAsync(id);
            if (project == null)
                return NotFound(new { message = $"Project with ID {id} not found" });

            var result = _mapper.Map<ProjectResponseDto>(project);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProjectCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var ownerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var project = _mapper.Map<Project>(dto);

            var created = await _projectService.CreateProjectWithOwnerAsync(project, ownerId);

            var result = _mapper.Map<ProjectResponseDto>(created);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProjectUpdateDto dto)
        {
            var existing = await _projectService.GetByIdAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Project with ID {id} not found" });

            _mapper.Map(dto, existing);
            await _projectService.UpdateAsync(existing);

            var result = _mapper.Map<ProjectResponseDto>(existing);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _projectService.GetByIdAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Project with ID {id} not found" });

            await _projectService.DeleteAsync(id);
            return Ok(new { message = $"Project {id} deleted" });
        }
    }
}
