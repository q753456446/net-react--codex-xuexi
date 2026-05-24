using Microsoft.AspNetCore.Mvc;
using TaskApi.Dtos;

namespace TaskApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly List<TaskItem> tasks =
[
    new TaskItem
    {
        Id = 1,
        Title = "学习 ASP.NET Core Controller",
        IsCompleted = true
    },
    new TaskItem
    {
        Id = 2,
        Title = "实现 GET /api/tasks",
        IsCompleted = false
    }
];

        [HttpGet()]
        public IEnumerable<TaskItemDto> GetTasks()
        {

            return tasks.Select(static task => new TaskItemDto
            {
                Id = task.Id,
                Title = task.Title,
                IsCompleted = task.IsCompleted,
            });

        }

        [HttpGet("{id:int}")]
        public ActionResult<TaskItemDto> GetTaskById(int id)
        {

            var task = tasks.FirstOrDefault(task => task.Id == id);

            if (task is null)
            {
                return NotFound();
            }
            var dto = new TaskItemDto
            {
                Id = task.Id,
                Title = task.Title,
                IsCompleted = task.IsCompleted
            };
            return Ok(dto);
        }



        public class TaskItem
        {
            public int Id { get; set; }
            public string? Title { get; set; }
            public bool IsCompleted { get; set; }
        }
    }
}
