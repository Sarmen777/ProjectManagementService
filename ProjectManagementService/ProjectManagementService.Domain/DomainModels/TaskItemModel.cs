using ProjectManagementService.Domain.EnumModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace ProjectManagementService.Domain.DomainModels
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public EnumModels.TaskStatus Status { get; set; } = EnumModels.TaskStatus.Pending;
        public DateTime? DueDate { get; set; }

        public int ProjectId { get; set; }

        [Required]
        public int AssignedUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public Project Project { get; set; }
        public User? AssignedUser { get; set; }
    }
}
