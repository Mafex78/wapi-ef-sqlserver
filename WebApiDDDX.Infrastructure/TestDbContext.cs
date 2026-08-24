using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Shared.Application;
using WebApiDDDX.Domain.Entities;

namespace WebApiDDDX.Infrastructure;

public class TestDbContext(DbContextOptions<TestDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<User> Users => Set<User>();
    
    /// <summary>
    /// Configurazione EF, registra in automatico i vari Configurator
    /// </summary>
    /// <param name="modelBuilder">Model builder</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        // modelBuilder.Entity<AttributeValueDb>().Navigation(e => e.AttributeValueI18Ns).AutoInclude(); // autoinclude degli attributeValueI18N negli AttributeValue
        // modelBuilder.HasDbFunction(() => MyDbFunctions.JsonValue(default(string), default(string)));
        base.OnModelCreating(modelBuilder);
    }
}