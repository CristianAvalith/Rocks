using Microsoft.EntityFrameworkCore;
using System.Reflection;
using ZoomRock.Persistance.Data.Tables;
namespace ZoomRock.Persistance.Data;

public class MyDbContext : DbContext
{
    public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
    {

    }
    public DbSet<Well> Wells { get; set; }
    public DbSet<Rock> Rocks { get; set; }
    public DbSet<Mark> Marks { get; set; }
    public DbSet<MarkDetail> MarkDetails { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
