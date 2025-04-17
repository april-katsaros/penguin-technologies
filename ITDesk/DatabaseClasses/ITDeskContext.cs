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
    public DbSet<ToolKitResource> ToolKitResources {get; set;}
    public DbSet<CleaningResource> CleaningResources {get; set;}
    public DbSet<CarResource> CarResources {get; set;}
    public DbSet<WorkTime> WorkTime {get; set;}
    public DbSet<Event> Events {get; set;}
    public DbSet<Review> Reviews {get; set;}
    public DbSet<InstallationTask> InstallationTasks {get; set;}
    public DbSet<MaintenanceTask> MaintenanceTasks {get; set;}
    public DbSet<RepairTask> RepairTasks {get; set;}
    public DbSet<SetupTask> SetupTasks {get; set;}
    public DbSet<RemoteEvent> RemoteEvents {get; set;}
    public string DbPath {get;}
    private const string dbHost = "dc303.dawsoncollege.qc.ca";
    private const string dbDatabase = "[your_database_here]";
    private const int dbPort = 5432;

    private string dbUsername;
    private string dbPassword;


    public ITDeskContext() {

        dbUsername = Environment.GetEnvironmentVariable("POSTGRES_USER_NAME");
        dbPassword = Environment.GetEnvironmentVariable("POSTGRES_USER_PASSWORD");

    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) 
        => optionsBuilder.UseNpgsql($"Host={dbHost};Port={dbPort};Database={dbDatabase};Username={dbUsername};Password={dbPassword}");

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.Entity<MaintenanceTask>()
            .Property(c => c.MaintainType)
            .HasConversion<string>();
    }

}