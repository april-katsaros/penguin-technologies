// using ITDesk;
// using ITDesk.DatabaseClasses;
// using ITDesk.EventClasses;
// using ITDesk.ResourceClasses;
// using ITDesk.UserClasses;
// using Task = ITDesk.EventClasses.Task;

/* The line `// Console.WriteLine("starting...");` is a commented-out line of code in C#. This means
that it is not being executed as part of the program. It is simply a comment that serves as a note
or reminder for the developer. In this case, it looks like it was intended to print out
"starting..." to the console at the beginning of the program execution, but it has been commented
out and is not active in the current code. */
Console.WriteLine("starting...");

// List<WorkTime> workTimes = DateTimeListGenerator.GenerateWorkTimes(9, 30, 17, 30, 2028);
// // List<Task> tasks = new List<Task>
// // {
// //     new SetupTask(),
// //     new InstallationTask(),
// //     new RepairTask()
// // };
// // User employee = new Employee("UE001", "Emp", "Lil", "Wayne", "he/him", new DateTime(1999, 1, 1), null, tasks, workTimes,
// //     new List<Review>());
// // tasks[0].Employees = new List<Employee>();
// // tasks[0].Employees.Add((Employee)employee);
// // ITDeskContext db = new ITDeskContext();
// // db.SetupTasks.Add((SetupTask)tasks[0]);
// // User client = new Client("UC001", "JohnDoe", "John", "Doe", "he/him", new DateTime(1999, 1, 1), "description1");

// // db.Users.Add(employee);
// // db.Users.Add(client);
// // Event event1 = new Event(client.Id, tasks[0], "desc", "ToDo", employee.Id, workTimes[0], new List<string>());
// // db.Events.Add(event1);
// // db.SaveChanges();

// // Review review = new Review(client.Id, "Dude was great", 4.5, employee.Id);

// // ITDeskContext db = new ITDeskContext();
// // db.WorkTime.AddRange(workTimes);
// // db.Reviews.Add(review);
// // db.SaveChanges();

// // ITDeskContext db = new ITDeskContext();
// // List<SetupTask> setupTasks = db.SetupTasks.ToList<SetupTask>();
// // List<User> users = db.Users.ToList<User>();
// // List<Event> events = db.Events.ToList<Event>();
// // Console.WriteLine(users.Count);
// // List<Review> reviews = db.Reviews.Where(r => r.EmployeeId == users[1].Id).ToList();
// // foreach (Review r in reviews)
// // {
// //     Console.WriteLine(r);
// // }
// // foreach (User u in users)
// // {
// //     Console.WriteLine(u);
// // }
// // foreach (SetupTask t in setupTasks)
// // {
// //     Console.WriteLine(t.Employees.Count);
// // }
// // foreach (Event e in events)
// // {
// //     Console.WriteLine(e);
// // }
// // List<Event> events = new List<Event>();
// // List<Task> tasks = new List<Task>
// // {
// //     new SetupTask(),
// //     new InstallationTask(),
// //     new RepairTask()
// // };
// ITDeskContext db = new ITDeskContext();
// // List<User> users = new List<User>();
// // Client client = new Client("UC001", "JohnDoe", "John", "Doe", "he/him", new DateTime(1999, 1, 1), "description1");
// // Review review = new Review("UC001", "Dude was great", 4.5, "UE001");
// // Review review2 = new Review("UC001", "Dude was great", 4.5, "UE001");
// // List<Review> reviews = new(){review, review2};
// // Employee employee = new Employee("UE001", "Emp", "Lil", "Wayne", "he/him", new DateTime(1999, 1, 1), null, tasks, workTimes, reviews);

// // users.Add(client);
// // users.Add(employee);
// // dbLoader.ExportUsers(users);
// List<Resource> resources = new List<Resource>();
// resources.Add(new ToolKitResource("ToolKit", workTimes, new List<Tool>() {Tool.Hammer, Tool.PhillipsHeadScrewDriver, Tool.ZipTies}));
// resources.Add(new CarResource("Car", workTimes, 50.0, 10.0));
// resources.Add(new CleaningResource("Cleaning", workTimes, new List<ProductInfo>(){new(Product.CompressedAir, 50), new(Product.ThermalPaste, 20), new(Product.MicroFiberCloth, 50)}));
// // events.Add(new RemoteEvent("UC001", new SetupTask(), "desc", "3905 Edouard Montpetit Blvd, Montreal, QC H3T 1L1", "ToDo",new MapsApi.RouteResult()
//         // {
//         //     Distance = 500,//in metres
//         //     Duration = "10 min",
//         // }) {
//         //     Resources = new List<Resource>() {resources[0]},
//         //     EmployeeId = "UE001",
//         //     ResourceIds = new List<string>() {resources[0].Id},
//         // });
// // dbLoader.ExportResources(resources);
// // dbLoader.ExportEvents(events);
// List<Event> events = dbLoader.LoadEvents();
// events[0].Description = "new desc";
// dbLoader.ExportEvents(events);
// db.SaveChanges();
// Console.WriteLine("EVENTS");
// // Console.WriteLine(users.Count);
// // Console.WriteLine(events.Count);
// // foreach(User u in users) Console.WriteLine(u);
// // foreach(Event @event in events) Console.WriteLine(@event);
// // List<User> u = dbLoader.LoadUsers();
// // foreach(User user in u) {
// //     if(user is Employee) {
// //         Employee emp = (Employee)user;
// //         Console.WriteLine(emp.Reviews.Count());
// //         Console.WriteLine(emp.Events.Count());
// //         Console.WriteLine(emp.WorkingHours.Count());
// //         Console.WriteLine(emp.Specialties.Count());
// //     }
// // }
// // List<Review> r = db.Reviews.ToList<Review>();
// // foreach(Review rev in r) {
// //     Console.WriteLine(rev.EmployeeId);
// // }
// // List<Event> e = dbLoader.LoadEvents();
// // Console.WriteLine("EVENT");
// // foreach(Event @event in e) {
// //     Console.WriteLine(@event.Id);
// //     Console.WriteLine(@event.ClientId);
// //     Console.WriteLine(@event.TaskId);
    
// //     Console.WriteLine(@event.Task);
// //     Console.WriteLine(@event.Description);
// //     Console.WriteLine(@event.Status);
// //     Console.WriteLine(@event.Date);
// //     Console.WriteLine(@event.ResourceIds.Count());
// //     Console.WriteLine(@event.Task.Id);
// //     Console.WriteLine(@event.EmployeeId);
// //     Console.WriteLine("resources"+@event.ResourceIds[0]);
// //     Console.WriteLine(@event.Resources);
// //     if(@event is RemoteEvent) {
// //         Console.WriteLine("remote event");
// //         RemoteEvent remote = (RemoteEvent)@event;
// //         Console.WriteLine(remote.RouteResult.Distance);
// //         Console.WriteLine(remote.RouteResult.Duration);
// //     }
// // }
// // // dbLoader.ExportResources(resources);
// // // db.SaveChanges();
// // List<Resource> re = dbLoader.LoadResources();
// // foreach(Resource resource in re) {
// //     Console.WriteLine(resource.Id);
// //     Console.WriteLine(resource.WorkTimes.Count());
// //     Console.WriteLine("event" + resource.Events.Count());
// //     // Console.WriteLine(resource);
// //     if(resource is CleaningResource) {
// //         CleaningResource cr = (CleaningResource)resource;
// //         Console.WriteLine(cr.Products.Count());
// //         // Console.WriteLine(cr);
// //     }
// // }

// // List<CleaningResource> crs = db.CleaningResources.ToList<CleaningResource>();
// // foreach(CleaningResource cr in crs) {
// //     Console.WriteLine(cr.Products.Count());
// //     foreach(ProductInfo pi in cr.Products) {
// //         Console.WriteLine(pi);
// //     }
// // }

// // List<CarResource> cars = db.CarResources.ToList<CarResource>();
// // foreach(CarResource car in cars) {
// //     Console.WriteLine(car.GasConsumption);
// //     Console.WriteLine(car.AvailableGas);
// //     Console.WriteLine(car.WorkTimes.Count());
// //     Console.WriteLine(car.Events.Count());
// // }

// // Authenticator a = new Authenticator();
// // (byte[]hash, byte[]salt) pass = a.HashPassword("password");
// // Password password = new Password("UC001", pass.hash, pass.salt);
// // dbLoader.ExportPasswords(new List<Password>() {password});
// // dbLoader.SaveChanges();

// // List<Password> passwords = dbLoader.LoadPasswords();
// // foreach(Password p in passwords) {
// //     Console.WriteLine(p.UserId);
// //     Console.WriteLine(p.Salt.Length);
// //     Console.WriteLine(p.Hash.Length);
// //     Console.WriteLine(p);
// // }