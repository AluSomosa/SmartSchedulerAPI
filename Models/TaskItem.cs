namespace SmartSchedulerAPI.Models
{
    public class TaskItem
    {
        public string Title { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public int EstimatedHours { get; set; }
    }
}

