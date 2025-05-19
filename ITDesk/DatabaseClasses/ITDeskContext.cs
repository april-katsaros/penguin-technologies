using ITDesk.UserClasses;
using ITDesk.EventClasses;
using ITDesk.ResourceClasses;
using Microsoft.EntityFrameworkCore;

namespace ITDesk.DatabaseClasses;
/// <summary>
/// Author: April Katsaros
/// </summary>

public class ITDeskContext : DbContext {
    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<Admin> Admins {get; set;}
    public virtual DbSet<Client> Clients {get; set;}
    public virtual DbSet<Employee> Employees {get; set;}
    public virtual DbSet<Password> Passwords { get; set; }
    public virtual DbSet<Resource> Resources {get; set;}
    public virtual DbSet<ToolKitResource> ToolKitResources {get; set;}
    public virtual DbSet<CleaningResource> CleaningResources {get; set;}
    public virtual DbSet<CarResource> CarResources {get; set;}
    public virtual DbSet<WorkTime> WorkTime {get; set;}
    public virtual DbSet<Event> Events {get; set;}
    public virtual DbSet<Review> Reviews {get; set;}
    public virtual DbSet<EventClasses.Task> Tasks {get; set;}
    public virtual DbSet<InstallationTask> InstallationTasks {get; set;}
    public virtual DbSet<MaintenanceTask> MaintenanceTasks {get; set;}
    public virtual DbSet<RepairTask> RepairTasks {get; set;}
    public virtual DbSet<SetupTask> SetupTasks {get; set;}
    public virtual DbSet<RemoteEvent> RemoteEvents {get; set;}
    public virtual DbSet<ProductInfo> ProductInfos {get; set;}
    public virtual DbSet<MapsApi.RouteResult> RouteResults {get; set;}
    private readonly string DbHost = Environment.GetEnvironmentVariable("DB_HOST");
    private readonly string DbDatabase = Environment.GetEnvironmentVariable("DB_DATABASE");
    private readonly string DbPort = Environment.GetEnvironmentVariable("DB_PORT");
    private readonly string DbUsername = Environment.GetEnvironmentVariable("DB_USER");
    private readonly string DbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD");
    
    /// <summary>
    /// Constructor for the ITDeskContext
    /// </summary>
    public ITDeskContext() {
    }

    /// <summary>
    /// Sets up the connection to the database
    /// </summary>
    /// <param name="optionsBuilder"></param>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql($"Host={DbHost};Port={DbPort};Database={DbDatabase};Username={DbUsername};Password={DbPassword};");

    /// <summary>
    /// Sets up the database
    /// </summary>
    /// <param name="modelBuilder"></param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MaintenanceTask>()
            .Property(c => c.MaintainType)
            .HasConversion<string>();
        modelBuilder.HasDefaultSchema("itdesk");
    }

}