using System.Collections.Generic;

namespace SmartSchedulerAPI.Models
{
    public class Project
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public List<TaskItem> Tasks { get; set; } = new();
    }
}

