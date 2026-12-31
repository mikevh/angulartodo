using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using todo;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<TodoContext>(o => o.UseSqlServer(connectionString));
builder.Services.AddValidation();
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();
builder.Services.AddIdentityCore<AppUser>(o =>
    {
        o.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    })
    .AddEntityFrameworkStores<TodoContext>()
    .AddSignInManager();
builder.Services.Configure<IdentityPasskeyOptions>(o => o.ResidentKeyRequirement = "required");

var app = builder.Build();

app.UseStaticFiles();
app.MapTodoEndpoints();
app.MapAuthEndpoints();
app.MapFallback("/api/{**path}", () => Results.NotFound());
app.MapFallbackToFile("index.html");

app.Run();

public static class TodoEndpoints
{
    public static void MapTodoEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/todos");
        group.MapGet("/", GetTodos);
        group.MapGet("/{id:int}", GetById);
        group.MapPost("/", Create);
        group.MapPut("/{id:int}", Update);
        group.MapDelete("/{id:int}", Delete);
    }

    private static async Task<Ok<List<Todo>>> GetTodos(TodoContext db) =>
        TypedResults.Ok(
            await db.Todos
            .AsNoTracking()
            .OrderBy(t => t.Id)
            .ToListAsync()
        );
    
    private static async Task<Results<Ok<Todo>, NotFound>> GetById(int id, TodoContext db) =>
        await db.Todos.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id) is { } todo
                ? TypedResults.Ok(todo)
                : TypedResults.NotFound();
    
    private static async Task<Created<Todo>> Create(CreateTodoRequest r, TodoContext db)
    {
        var todo = new Todo { Title = r.Title };
        db.Todos.Add(todo);
        await db.SaveChangesAsync();
        return TypedResults.Created($"/api/todos/{todo.Id}", todo);
    }

    private static async Task<Results<NoContent, NotFound>> Update(int id, UpdateTodoRequest r, TodoContext db)
    {
        var existing = await db.Todos.FindAsync(id);
        if (existing is null) return TypedResults.NotFound();

        existing.Title = r.Title;
        existing.IsDone = r.IsDone;
        await db.SaveChangesAsync();

        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> Delete(int id, TodoContext db)
    {
        var deleted = await db.Todos.Where(t => t.Id == id).ExecuteDeleteAsync();
        return deleted == 0 ? TypedResults.NotFound() : TypedResults.NoContent();
    }
    
}

public record CreateTodoRequest([Required, MaxLength(200)] string Title);
public record UpdateTodoRequest([Required, MaxLength(200)] string Title, bool IsDone);