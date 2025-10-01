using BlazorAPI.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BlazorAPI.Data; 
public class ToDoDbContext:DbContext {
    public ToDoDbContext(DbContextOptions options):base(options) {    
    }

    public DbSet<Mission> Missions => Set<Mission>();  //DbSet pro vytvoření tabulky s úkoly v db

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);
        var mission = new Mission();
        //předvyplnění tabulky s úkoly
        modelBuilder.Entity<Mission>().HasData( 
            new Mission() { Id = 1, Title = "Naučit se Blazor", IsCompleted = false },
            new Mission() { Id = 2, Title = "Naučit se EF Core", IsCompleted = false },
            new Mission() { Id = 3, Title = "Uvařit oběd", IsCompleted = false },
            new Mission() { Id = 4, Title = "Naučit se C#", IsCompleted = true },
            new Mission() { Id = 5, Title = "Naučit se SQL", Deadline = DateTime.Today.AddDays(24), IsCompleted = false },
            new Mission() { Id = 6, Title = "Naučit se HTML a CSS", Deadline=DateTime.Today.AddDays(-14), IsCompleted = true },
            new Mission() { Id = 7, Title = "Naučit se TypeScript", Deadline = DateTime.Today.AddDays(-2), IsCompleted = true }
        );
    }
}

//DesignTimeDbContextFactory slouží k tomu, aby nástroje Entity Frameworku (např. migrace) mohly vytvořit instanci DbContextu během vývoje.
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ToDoDbContext> {
    public ToDoDbContext CreateDbContext(string[] args) {
        var optionsBuilder = new DbContextOptionsBuilder<ToDoDbContext>();
        optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=ToDoApiDb;Trusted_Connection=True;MultipleActiveResultSets=true");
        return new ToDoDbContext(optionsBuilder.Options);
    }
}