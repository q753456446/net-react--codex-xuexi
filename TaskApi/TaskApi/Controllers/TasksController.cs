using Microsoft.AspNetCore.Mvc;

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
        public IEnumerable<TaskItem> GetTasks()
        {
            return tasks;

        }
        public class TaskItem
        {
            public int Id { get; set; }
            public string? Title { get; set; }
            public bool IsCompleted { get; set; }
        }
    }
}
