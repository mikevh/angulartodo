using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using todo;

public class TodoContext : IdentityUserContext<AppUser>
{
    public TodoContext(DbContextOptions<TodoContext> options) : base(options) { }
    
    public DbSet<Todo> Todos => Set<Todo>();
    
    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);
        mb.Entity<Todo>().Property(t => t.Title).HasMaxLength(200);
    }

}