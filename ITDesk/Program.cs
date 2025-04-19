using ITDesk;
using ITDesk.DatabaseClasses;
using ITDesk.EventClasses;
using ITDesk.UserClasses;
using Task = ITDesk.EventClasses.Task;

Console.WriteLine("starting...");

List<WorkTime> workTimes = DateTimeListGenerator.GenerateWorkTimes(9, 30, 17, 30, 2028);
List<Task> tasks = new List<Task>
{
    new SetupTask(),
    new InstallationTask(),
    new RepairTask()
};
User employee = new Employee("UE001", "Emp", "Lil", "Wayne", "he/him", new DateTime(1999, 1, 1), null, tasks, workTimes,
    new List<Review>());
tasks[0].Employees = new List<Employee>();
tasks[0].Employees.Add((Employee)employee);
ITDeskContext db = new ITDeskContext();
db.SetupTasks.Add((SetupTask)tasks[0]);
User client = new Client("UC001", "JohnDoe", "John", "Doe", "he/him", new DateTime(1999, 1, 1), "description1");

db.Users.Add(employee);
db.Users.Add(client);
Event event1 = new Event(client.Id, tasks[0], "desc", "ToDo", employee.Id, workTimes[0], new List<string>());
db.Events.Add(event1);
db.SaveChanges();

// Review review = new Review(client.Id, "Dude was great", 4.5, employee.Id);

// ITDeskContext db = new ITDeskContext();
// db.WorkTime.AddRange(workTimes);
// db.Reviews.Add(review);
// db.SaveChanges();

// ITDeskContext db = new ITDeskContext();
List<SetupTask> setupTasks = db.SetupTasks.ToList<SetupTask>();
List<User> users = db.Users.ToList<User>();
List<Event> events = db.Events.ToList<Event>();
Console.WriteLine(users.Count);
List<Review> reviews = db.Reviews.Where(r => r.EmployeeId == users[1].Id).ToList();
foreach (Review r in reviews)
{
    Console.WriteLine(r);
}
foreach (User u in users)
{
    Console.WriteLine(u);
}
foreach (SetupTask t in setupTasks)
{
    Console.WriteLine(t.Employees.Count);
}
foreach (Event e in events)
{
    Console.WriteLine(e);
}
