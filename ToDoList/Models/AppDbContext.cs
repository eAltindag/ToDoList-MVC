using Microsoft.EntityFrameworkCore;

namespace ToDoList.Models;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<ToDo> ToDos { get; set; }
}
