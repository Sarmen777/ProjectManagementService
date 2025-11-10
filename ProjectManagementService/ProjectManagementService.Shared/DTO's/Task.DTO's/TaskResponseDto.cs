using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementService.Shared.DTO_s.Task.DTO_s
{
    public class TaskResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Domain.EnumModels.TaskStatus Status { get; set; }
        public DateTime? DueDate { get; set; }

        public int ProjectId { get; set; }
        public int? AssignedUserId { get; set; }
        public string? AssignedUserName { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
