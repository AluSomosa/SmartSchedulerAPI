using SmartSchedulerAPI.Models;

namespace SmartSchedulerAPI.Services
{
    public class SchedulerService
    {
        public Dictionary<DateTime, List<string>> GenerateSchedule(List<TaskItem> tasks)
        {
            var plan = new Dictionary<DateTime, List<string>>();
            var sortedTasks = tasks.OrderBy(t => t.DueDate).ToList();

            foreach (var task in sortedTasks)
            {
                int hoursLeft = task.EstimatedHours;
                DateTime date = DateTime.Today;
                while (date <= task.DueDate && hoursLeft > 0)
                {
                    if (!plan.ContainsKey(date))
                        plan[date] = new List<string>();

                    if (plan[date].Count < 3) // max 3 tasks per day
                    {
                        plan[date].Add(task.Title);
                        hoursLeft -= 2;
                    }
                    date = date.AddDays(1);
                }
            }
            return plan;
        }
    }
}

