using ITDesk;
using ITDesk.DatabaseClasses;
using ITDesk.EventClasses;
using ITDesk.UserClasses;
using Task = ITDesk.EventClasses.Task;

Console.WriteLine("starting...");
/* Add Data
List<WorkTime> workTimes = DateTimeListGenerator.GenerateWorkTimes(9, 30, 17, 30, 2028);
List<Task> tasks = new List<Task>
{
    new SetupTask(),
    new InstallationTask(),
    new RepairTask()
};

User client = new Client("UC001", "JohnDoe", "John", "Doe", "he/him", new DateTime(1999, 1, 1), "description1");
User employee = new Employee("UE001", "Emp", "Lil", "Wayne", "he/him", new DateTime(1999, 1, 1), null, tasks, workTimes,
    new List<Review>());

Review review = new Review("UC001", "Dude was great", 4.5, "UE001");

ITDeskContext db = new ITDeskContext();
db.Users.Add(client);
db.WorkTime.AddRange(workTimes);
db.Users.Add(employee);
db.Reviews.Add(review);
db.SaveChanges();
*/
/* Pull
ITDeskContext db = new ITDeskContext();
List<User> users = db.Users.ToList<User>();
Console.WriteLine(users.Count);
List<Review> reviews = db.Reviews.Where(r => r.EmployeeId == users[1].Id).ToList();
foreach (Review r in reviews)
{
    Console.WriteLine(r);
}
*/
