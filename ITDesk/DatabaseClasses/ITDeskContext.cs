using ITDesk.UserClasses;
using ITDesk.EventClasses;
using ITDesk.ResourceClasses;
using Microsoft.EntityFrameworkCore;

namespace ITDesk.DatabaseClasses;
/// <summary>
/// Author: April Katsaros
/// </summary>

public class ITDeskContext : DbContext {
    public DbSet<User> Users { get; set; }
    public DbSet<Admin> Admins {get; set;}
    public DbSet<Client> Clients {get; set;}
    public DbSet<Employee> Employees {get; set;}
    public DbSet<Password> Passwords { get; set; }
    public DbSet<Resource> Resources {get; set;}
    public DbSet<ToolKitResource> ToolKitResources {get; set;}
    public DbSet<CleaningResource> CleaningResources {get; set;}
    public DbSet<CarResource> CarResources {get; set;}
    public DbSet<WorkTime> WorkTime {get; set;}
    public DbSet<Event> Events {get; set;}
    public DbSet<Review> Reviews {get; set;}
    public DbSet<EventClasses.Task> Tasks {get; set;}
    public DbSet<InstallationTask> InstallationTasks {get; set;}
    public DbSet<MaintenanceTask> MaintenanceTasks {get; set;}
    public DbSet<RepairTask> RepairTasks {get; set;}
    public DbSet<SetupTask> SetupTasks {get; set;}
    public DbSet<RemoteEvent> RemoteEvents {get; set;}
    public DbSet<ProductInfo> ProductInfos {get; set;}
    public DbSet<MapsApi.RouteResult> RouteResults {get; set;}
    private readonly string DbHost = Environment.GetEnvironmentVariable("DB_HOST");
    private readonly string DbDatabase = Environment.GetEnvironmentVariable("DB_DATABASE");
    private readonly string DbPort = Environment.GetEnvironmentVariable("DB_PORT");
    private readonly string DbUsername = Environment.GetEnvironmentVariable("DB_USER");
    private readonly string DbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD");
    
    
    public ITDeskContext() {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) 
        => optionsBuilder.UseNpgsql($"Host={DbHost};Port={DbPort};Database={DbDatabase};Username={DbUsername};Password={DbPassword}");

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.Entity<MaintenanceTask>()
            .Property(c => c.MaintainType)
            .HasConversion<string>();
    }

}