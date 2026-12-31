using System.ComponentModel.DataAnnotations;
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
builder.Services.AddAuthorization();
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

public record CreateTodoRequest([Required, MaxLength(200)] string Title);
public record UpdateTodoRequest([Required, MaxLength(200)] string Title, bool IsDone);