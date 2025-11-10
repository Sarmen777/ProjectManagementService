using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementService.Domain.EnumModels;
using ProjectManagementService.Domain.Interfaces.Services;
using ProjectManagementService.Shared.DTO_s.ProjectMember.DTO_s;

namespace ProjectManagementService.PL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public class ProjectMembersController : ControllerBase
    {
        private readonly IProjectMemberService _memberService;
        private readonly IMapper _mapper;

        public ProjectMembersController(IProjectMemberService memberService , IMapper mapper)
        {
            _memberService = memberService;
            _mapper = mapper;
        }

        [HttpGet("project/{projectId}")]
        public async Task<IActionResult> GetMembersByProjectId(int projectId)
        {
            var members = await _memberService.GetMembersByProjectIdAsync(projectId);
            var result = _mapper.Map<IEnumerable<ProjectMemberResponseDto>>(members);
            return Ok(result);
        }

        [HttpGet("{projectId:int}/{userId:int}")]
        public async Task<IActionResult> GetMember(int projectId, int userId)
        {
            var member = await _memberService.GetMemberAsync(projectId, userId);
            if (member == null)
                return NotFound(new { message = $"User {userId} is not part of project {projectId}" });

            var result = _mapper.Map<ProjectMemberResponseDto>(member);
            return Ok(result);
        }

        [HttpGet("{projectId}/{userId}/exists")]
        public async Task<IActionResult> IsUserInProject(int projectId, int userId)
        {
            var exists = await _memberService.IsUserInProjectAsync(projectId, userId);
            return Ok(new { IsMember = exists });
        }

        [HttpPost("{projectId}/add")]
        public async Task<IActionResult> AddMember(int projectId, [FromQuery] int userId, [FromQuery] ProjectRole role = ProjectRole.Member)
        {
            await _memberService.AddMemberAsync(projectId, userId, role);
            return Ok(new { message = $"User {userId} added to project {projectId} as {role}" });
        }

        [HttpPut("{projectId}/update/{userId}")]
        public async Task<IActionResult> UpdateMember(int projectId, int userId, [FromBody] ProjectMemberUpdateDto dto)
        {
            var existing = await _memberService.GetMemberAsync(projectId, userId);
            if (existing == null)
                return NotFound(new { message = $"User {userId} not found in project {projectId}" });

            existing.Role = dto.Role;
            await _memberService.UpdateAsync(existing);

            return Ok(new { message = $"User {userId} role updated to {dto.Role} in project {projectId}" });
        }

        [HttpDelete("{projectId}/remove/{userId}")]
        public async Task<IActionResult> RemoveMember(int projectId, int userId)
        {
            await _memberService.RemoveMemberAsync(projectId, userId);
            return Ok(new { message = $"User {userId} removed from project {projectId}" });
        }
    }
}
