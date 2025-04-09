using ITDesk.UserClasses;
using ITDesk.EventClasses;
using ITDesk.ResourceClasses;
using Microsoft.EntityFrameworkCore;

namespace ITDesk.DatabaseClasses;


public class ITDeskContext : DbContext {
    public DbSet<User> Users {get; set;}
    public DbSet<Resource> Resources {get; set;}
    public DbSet<WorkTime> WorkTime {get; set;}
    public DbSet<Event> Events {get; set;}
    public DbSet<Review> Reviews {get; set;}
    public DbSet<InstallationTask> InstallationTasks {get; set;}
    public DbSet<MaintenanceTask> MaintenanceTasks {get; set;}
    public DbSet<RepairTask> RepairTasks {get; set;}
    public DbSet<SetupTask> SetupTasks {get; set;}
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

    // protected override void OnModelCreating(ModelBuilder modelBuilder) {
    //     modelBuilder.Entity<EventClasses.Task>()
    //         .HasDiscriminator(b => b.GetType());

    //     modelBuilder.Entity<EventClasses.Task>()
    //         .Property(e => e.GetType())
    //         .HasMaxLength(200)
    //         .HasColumnName("tasktype");
            
    //     modelBuilder.Entity<MaintenanceTask>();
    //     modelBuilder.Entity<RepairTask>();
    //     modelBuilder.Entity<SetupTask>();

    //     modelBuilder
    //     .Entity<EventClasses.Task>()
    //     .Property(e => e.PaymentType)
    //     .HasConversion(
    //         v => v.ToString(),
    //         v => (PaymentType)Enum.Parse(typeof(PaymentType), v));
    // }

}