using Microsoft.AspNetCore.Mvc;
using SmartSchedulerAPI.Models;
using SmartSchedulerAPI.Services;

namespace SmartSchedulerAPI.Controllers
{
    [ApiController]
    [Route("api/v1/projects/{projectId}/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly SchedulerService _service = new();

        [HttpPost]
        public IActionResult Post(Guid projectId, [FromBody] List<TaskItem> tasks)
        {
            if (tasks == null || !tasks.Any())
                return BadRequest("Task list cannot be empty.");

            var plan = _service.GenerateSchedule(tasks);
            return Ok(new { projectId, schedule = plan });
        }
    }
}

