using System.Reflection;
using Microsoft.EntityFrameworkCore;
using VirtoCommerce.Platform.Data.Infrastructure;

namespace AndrewEhloOrg.TestG.Data.Repositories;

public class TestGDbContext : DbContextBase
{
    public TestGDbContext(DbContextOptions<TestGDbContext> options)
        : base(options)
    {
    }

    protected TestGDbContext(DbContextOptions options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //modelBuilder.Entity<TestGEntity>().ToTable("TestG").HasKey(x => x.Id);
        //modelBuilder.Entity<TestGEntity>().Property(x => x.Id).HasMaxLength(IdLength).ValueGeneratedOnAdd();

        switch (Database.ProviderName)
        {
            case "Pomelo.EntityFrameworkCore.MySql":
                modelBuilder.ApplyConfigurationsFromAssembly(Assembly.Load("AndrewEhloOrg.TestG.Data.MySql"));
                break;
            case "Npgsql.EntityFrameworkCore.PostgreSQL":
                modelBuilder.ApplyConfigurationsFromAssembly(Assembly.Load("AndrewEhloOrg.TestG.Data.PostgreSql"));
                break;
            case "Microsoft.EntityFrameworkCore.SqlServer":
                modelBuilder.ApplyConfigurationsFromAssembly(Assembly.Load("AndrewEhloOrg.TestG.Data.SqlServer"));
                break;
        }
    }
}
