var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapTodoEndpoints();

app.Run();

public static class TodoEndpoints
{
    public static void MapTodoEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/todos");
        group.MapGet("/", () => new []
        {
            new Todo(1, "Learn Minimal APIs", true),
            new Todo(2, "Build a web app", false)
        });
    }
}

public record Todo(int Id, string Title, bool IsDone);