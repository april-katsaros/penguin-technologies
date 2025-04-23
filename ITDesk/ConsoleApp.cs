
// using System.Collections;
// using System.Runtime.InteropServices;
// using ITDesk.DataLoadingClasses;
// using ITDesk.EventClasses;
// using ITDesk.ResourceClasses;
// using ITDesk.UserClasses;
// using Task = ITDesk.EventClasses.Task;

// namespace ITDesk;
// /// <summary>
// /// Author: April Katsaros and Tin Tran
// /// This method is where the program will begin running from
// /// </summary>
// public class ConsoleApp {
//     private static ResourceManager resourceManager;
//     private static FileLoader fileLoader;
//     private static SessionManager sessionManager;
//     private static Authenticator authenticator;
//     private static UserManagement userManagement;
//     private static EventManager eventManager;
//     private static ConsoleDisplay consoleDisplay;
//     private static HashSet<int> options;
    
//     /// <summary>
//     /// Constructor for ConsoleApp class
// /// </summary>
//     public ConsoleApp() {
//         authenticator = new Authenticator();
//         fileLoader = new FileLoader();
//         resourceManager = new ResourceManager(fileLoader.LoadResources());
//         sessionManager = new SessionManager();
//         userManagement = new UserManagement(fileLoader.LoadUsers(), fileLoader.LoadPasswords());
//         eventManager = new EventManager(fileLoader.LoadEvents());
//         consoleDisplay = new ConsoleDisplay();
//         options = new HashSet<int>();
//     }

//     /// <summary>
//     /// Runs the app
//     /// </summary>
//     public void RunApp() {
//         bool hasExited = false;
//         while(true) {
//             if(hasExited || sessionManager.ActiveUser != null) break;
//             hasExited = ShowLoginScreen();
//         }
//         hasExited = false;
//         while(!hasExited && sessionManager.ActiveUser != null) {
//             hasExited = ShowHomeScreen();
//             if(hasExited) break;
//         }
//     }

//     /// <summary>
//     /// Displays and handles the functionality of the home screen
//     /// </summary>
//     /// <returns>True if the user has logged in successfully, false if not</returns>
//     private static bool ShowHomeScreen() {
//         const int NUM_OPTIONS = 3;
//         consoleDisplay.ClearScreen();
//         SetHomeScreenOptions();
//         Console.WriteLine(consoleDisplay.DisplayOptions());
//         Console.WriteLine("\nPlease select an option: ");
//         SetValidOptions(NUM_OPTIONS);
//         switch(GetValidInput()) {
//             case 1:
//                 ShowUserManagementScreen();
//                 break;
//             case 2:
//                 ShowEventManagementScreen();
//                 break;
//             case 3:
//                 ExitApp();
//                 return true;
//         }
//         return false;
//     }

//     /// <summary>
//     /// Sets the home screen options for the user to choose from
//     /// </summary>
//     private static void SetHomeScreenOptions() {
//         List<string> homeScreenOptions = new List<string>() {
//             "Manage User",
//             "Manage Events",
//             "Exit"
//         };
//         consoleDisplay.Options = homeScreenOptions;
//     }

//     /// <summary>
//     /// Displays and handles the functionality of the login/registration screen
//     /// </summary>
//     /// <returns>True if the user has decided to exit the program, false if not</returns>
//     private static bool ShowLoginScreen() {
//         int NUM_OPTIONS = 3;
//         consoleDisplay.ClearScreen();
//         string welcomeMessage = consoleDisplay.DisplayWelcome();
//         PrintAndSleep(welcomeMessage, 2000);
        
//         consoleDisplay.ClearScreen();        
//         SetValidOptions(NUM_OPTIONS);
//         SetMainMenuOptions();
//         Console.WriteLine(consoleDisplay.DisplayOptions());
//         Console.WriteLine("\nPlease select an option: ");
//         switch (GetValidInput()) {
//             case 1: // Login
//                 LoginUser();
//                 break;
//             case 2: // Register
//                 RegisterUser();
//                 break;
//             case 3: // Exit
//                 ExitApp();
//                 return true;
//             default:    
//                 Console.WriteLine("Invalid option. Please try again.");
//                 break;
//             };
//         return false;
//     }

//     /// <summary>
//     /// Exits the program and exports data
//     /// </summary>
//     private static void ExitApp() {
//         consoleDisplay.ClearScreen();
//         fileLoader.ExportEvents(eventManager.Events);
//         fileLoader.ExportPasswords(userManagement.Passwords);
//         fileLoader.ExportResources(resourceManager.Resources);
//         fileLoader.ExportUsers(userManagement.Users);
//         PrintAndSleep("Exiting the program...", 3000);
//         // https://learn.microsoft.com/en-us/dotnet/api/system.environment.exit?view=net-9.0
//         Environment.Exit(0);
//     }

//     /// <summary>
//     /// Gets a valid input from the user
//     /// </summary>
//     /// <returns>The valid input</returns>
//     private static int GetValidInput() {
//         int input = 0;
//         int max = options.Count;
//         int min = 1;
//         while (true) {
//             try {
//                 input = int.Parse(Console.ReadLine());
//                 if (input >= min && input <= max) break;
//                 else Console.WriteLine($"Please enter a number between {min} and {max}.");
//             } 
//             catch (FormatException) {
//                 PrintAndSleep("Invalid input. Please enter a number.", 2000);
//             }
//         }
//         return input;
//     }
    

//     /// <summary>
//     /// Sets the valid options for the user to choose from
//     /// </summary>
//     /// <param name="numOptions">The number of valid options</param>
//     private static void SetValidOptions(int numOptions) {
//         options.Clear();
//         for(int i = 0; i < numOptions; i++) options.Add(i+1);
//     }

//     /// <summary>
//     /// Sets the main menu options for the user to choose from
//     /// </summary>
//     private static void SetMainMenuOptions() {
//         List<string> mainMenuOptions = new List<string>() {
//             "Login",
//             "Register",
//             "Exit"
//         };
//         consoleDisplay.Options = mainMenuOptions;
//     }

//     /// <summary>
//     /// Logs a user in to the application
//     /// </summary>
//     private static void LoginUser() {
//         consoleDisplay.ClearScreen();
//         Console.WriteLine("Please enter your username (type q to go back): ");
//         string username = Console.ReadLine().Trim();
//         if(username.ToLower() == "q") return;
//         Console.WriteLine("Please enter your password (type q go back): ");
//         string password = Console.ReadLine();
//         if(password.ToLower() == "q") return;
//         User? user = userManagement.GetUserByUsername(username);
//         if (user != null) PerformLoginProcedure(user, password);
//         else PrintAndSleep("User not found. Please try again.", 2000);
//     }

//     /// <summary>
//     /// Performs the actual methods needed for log in
//     /// </summary>
//     /// <param name="user">The user that is attempting to log in</param>
//     /// <param name="password">The password the user has inputted</param>
//     private static void PerformLoginProcedure(User? user, string inputPassword) {
//         Password? userPassword = userManagement.GetPassword(user.Id);
//         bool successfulLogin = userPassword != null && authenticator.VerifyPassword(inputPassword, userPassword.Hash, userPassword.Salt);
//         if (successfulLogin) ManageSuccessfulLogin(user);
//         else PrintAndSleep("Invalid username or password. Please try again.", 2000);
//     }

//     /// <summary>
//     /// Manages a successful login by setting the user as the active user and displaying a welcome message
//     /// </summary>
//     /// <param name="user">The user that will be logged in</param>
//     private static void ManageSuccessfulLogin(User user) {
//         sessionManager.LoginUser(user);
//         PrintAndSleep($"Welcome {user.Username}!", 2000);
//     }

//     /// <summary>
//     /// Prints a message then sleeps for a given amount of time
//     /// </summary>
//     /// <param name="message">The message that will be displayed</param>
//     /// <param name="sleepTime">The time in milliseconds that the application will pause for</param>
//     private static void PrintAndSleep(string message, int sleepTime) {
//         Console.WriteLine(message);
//         consoleDisplay.Sleep(sleepTime);
//     }

//     /// <summary>
//     /// Registers a new user
//     /// </summary>
//     private static void RegisterUser() {
//         try {
//             string userType = GetUserType();
//             Dictionary<string, object> fields = GetUserInfo(userType);
//             User createdUser = CreateUser(fields, userType);
//             if(createdUser == null) return;
//             sessionManager.LoginUser(createdUser);
//             userManagement.AddNewUser(createdUser);
//             AddPassword(fields);
//         }
//         catch(FormatException) {
//             PrintAndSleep("Invalid format for date of birth", 2000);
//         }
//     }

//     /// <summary>
//     /// Creates and adds the new password into the usermanagement class
//     /// </summary>
//     /// <param name="fields">The user fields</param>
//     private static void AddPassword(Dictionary<string, object> fields) {
//         (byte[] hash, byte[] salt) hashedPassword = authenticator.HashPassword(fields["password"].ToString());
//         Password createdPassword = new Password(fields["id"].ToString(), hashedPassword.hash, hashedPassword.salt);
//         userManagement.AddNewPassword(createdPassword);
//     }

//     /// <summary>
//     /// Creates users
//     /// </summary>
//     /// <param name="fields">The fields necessary for the constructor</param>
//     /// <param name="userType">The type of user class</param>
//     /// <returns>The newly created user</returns>
//     private static User CreateUser(Dictionary<string, object> fields, string userType) {
//         try {
//             User createdUser;
//             string userName = fields["username"].ToString();
//             string firstName = fields["first name"].ToString();
//             string lastName = fields["last name"].ToString();
//             string pronouns = fields["pronouns"].ToString();
//             string description = fields["description"].ToString();
//             DateTime dob = DateTime.Parse((string)fields["date of birth (yyyy/mm/dd)"]);
//             string id = userManagement.FindNextUserId(userType);
//             fields.Add("id", id);
//             if(userType == "Employee") createdUser = new Employee(
//                 id, userName, firstName, lastName, pronouns, dob, description, (List<Task>)fields["specialties"], (List<WorkTime>)fields["workTimes"], new List<Review>()
//             );
//             else if(userType == "Admin") createdUser = new Admin(
//                 id, userName, firstName, lastName, pronouns, dob, description
//             );
//             else createdUser = new Client(
//                 id, userName, firstName, lastName, pronouns, dob, description
//             );
//             return createdUser;
//         }
//         catch(ArgumentException e) {
//             Console.WriteLine(e);
//         }
//         return null;
//     }

//     /// <summary>
//     /// Gets user information that is necessary to create user objects
//     /// </summary>
//     /// <param name="userType">The string name of the user class</param>
//     /// <returns>A dictionary containing all the fields mapped to identifiers</returns>
//     private static Dictionary<string, object> GetUserInfo(string userType) {
//         string[] fields = GetFieldsArray();
//         Dictionary<string, object> fieldsAndAnswers = new Dictionary<string, object>{};
//         try {
//             consoleDisplay.ClearScreen();
//             foreach(string field in fields) fieldsAndAnswers.Add(field, GetInputForUserInfo(field));
//             if(userType == "Employee") GetEmployeeFields(fieldsAndAnswers);
//             return fieldsAndAnswers;
//         }
//         catch (ArgumentException e) {
//             PrintAndSleep(e.ToString(), 2000);
//         }
//         catch (FormatException) {
//             PrintAndSleep("The date of birth was incorrectly formatted.", 2000);
//         } 
//         return null;
//     }

//     /// <summary>
//     /// Returns an array that holds all the fields necessary for a user
//     /// </summary>
//     /// <returns>Array that holds user field names</returns>
//     private static string[] GetFieldsArray() {
//         return new string[]{
//             "username",
//             "password",
//             "first name",
//             "last name",
//             "pronouns",
//             "date of birth (yyyy/mm/dd)",
//             "description"
//         };
//     }

//     /// <summary>
//     /// Gets the fields necessary to create an employee and adds it to the fields and answers dictionary
//     /// </summary>
//     /// <param name="fieldsAndAnswers">The dictionary that will hold the necessary info for employees</param>
//     private static void GetEmployeeFields(Dictionary<string, object> fieldsAndAnswers) {
//         fieldsAndAnswers.Add("specialties", GetSpecialties());
//         // Employees will start with a contract that lasts 5 years, where they work from 9-5 
//         fieldsAndAnswers.Add("workTimes", DateTimeListGenerator.GenerateWorkTimes(9, 0, 17, 0, DateTime.UtcNow.Year+5));
//     }

//     /// <summary>
//     /// Gets the specialties of an employee
//     /// </summary>
//     /// <returns>Specialties of an employee</returns>
//     private static List<Task> GetSpecialties() {
//         int possibleOptions = 5;
//         List<Task> specialties = new List<Task>();
//         List<string> options = GetSpecialtiesOptions();
//         while(possibleOptions > 1) {
//             bool hasExited = AddToSpecialties(possibleOptions, specialties, options);
//             if(hasExited) break;
//             possibleOptions--;
//         }
//         return specialties;
//     }

//     /// <summary>
//     /// Adds to specialties list
//     /// </summary>
//     /// <param name="possibleOptions">The possible options</param>
//     /// <param name="specialties">The list of specialties</param>
//     /// <param name="options">The options of specialties</param>
//     /// <returns>True if the user decides to exit, false if not</returns>
//     private static bool AddToSpecialties(int possibleOptions, List<Task> specialties, List<string> options) {
//         consoleDisplay.Options = options;
//         consoleDisplay.ClearScreen();
//         SetValidOptions(possibleOptions);
//         Console.WriteLine(consoleDisplay.DisplayOptions());
//         Console.WriteLine("Pick your specialty: ");
//         int input = GetValidInput();
//         string task = consoleDisplay.Options[input-1];
//         if(task == "Exit") return true;
//         if(task != "Maintenance") specialties.Add(ParseSpecialty(task));
//         else {
//             GetMaintenanceType(specialties);
//             consoleDisplay.Options = options;
//         } 
//         consoleDisplay.Options.Remove(task);
//         return false;
//     }

//     /// <summary>
//     /// Returns the list of possible specialties
//     /// </summary>
//     /// <returns>The list of possible specialties</returns>
//     private static List<string> GetSpecialtiesOptions() {
//         return new List<string>() {
//             "Maintenance",
//             "Setup",
//             "Installation",
//             "Repair",
//             "Exit"
//         };
//     }

//     /// <summary>
//     /// Parses a task from a string
//     /// </summary>
//     /// <param name="task">The string version of the task</param>
//     /// <returns>The task</returns>
//     private static Task ParseSpecialty(string task) {
//         switch(task) {
//             case "Setup": return new SetupTask();
//             case "Installation": return new InstallationTask();
//             case "Repair": return new RepairTask();
//             default: return null;
//         }
//     }

//     /// <summary>
//     /// Gets the maintenance types of an employee
//     /// </summary>
//     /// <param name="specialties">Takes in specialties to add to the list</param>
//     private static void GetMaintenanceType(List<Task> specialties) {
//         Console.WriteLine("Choose the maintain type: ");
//         List<string> maintainTypeOptions = new() {
//             "Applying Thermal Paste",
//             "Deep Cleaning",
//             "Both"
//         };
//         SetValidOptions(maintainTypeOptions.Count);
//         consoleDisplay.Options = maintainTypeOptions;
//         Console.WriteLine(consoleDisplay.DisplayOptions());
//         int input = GetValidInput();
//         switch(input) {
//             case 1: 
//                 specialties.Add(new MaintenanceTask(MaintainType.ApplyThermalPaste));
//                 break;
//             case 2: 
//                 specialties.Add(new MaintenanceTask(MaintainType.DeepClean));
//                 break;
//             case 3:
//                 specialties.Add(new MaintenanceTask(MaintainType.ApplyThermalPaste));
//                 specialties.Add(new MaintenanceTask(MaintainType.DeepClean));
//                 break;
//         }
//     }

//     /// <summary>
//     /// Gets the input for a user field
//     /// </summary>
//     /// <param name="field">The field we want the info for</param>
//     /// <returns>The info</returns>
//     private static string GetInputForUserInfo(string field) {
//         Console.WriteLine($"Please enter your {field}: ");
//         return Console.ReadLine();
//     }

//     /// <summary>
//     /// Gets the type user during the registration process
//     /// </summary>
//     /// <returns>The user type</returns>
//     private static string GetUserType() {
//         List<string> userTypeOptions = new List<string>() {
//             "Admin",
//             "Employee",
//             "Client"
//         };
//         SetValidOptions(userTypeOptions.Count);
//         consoleDisplay.Options = userTypeOptions;
//         Console.WriteLine("Please select a user type: ");
//         Console.WriteLine(consoleDisplay.DisplayOptions());
//         int input = GetValidInput();
//         return userTypeOptions[input-1];
//     }

//     /// <summary>
//     /// Handles the various ways to manage the current user
//     /// </summary>
//     private static void ShowUserManagementScreen() {
//         const int NUM_OPTIONS = 6;
//         consoleDisplay.ClearScreen();
//         SetUserManagementOptions();
//         SetValidOptions(NUM_OPTIONS);
//         Console.WriteLine(consoleDisplay.DisplayOptions());
//         Console.WriteLine("\nPlease select an option: ");
//         HandleInputForUserManagement();
//     }

//     /// <summary>
//     /// Handles the user input for user management
//     /// </summary>
//     private static void HandleInputForUserManagement() {
//         switch(GetValidInput()) {
//             case 1:
//                 ViewUserDetails();
//                 break;
//             case 2:
//                 UpdatePassword();
//                 break;
//             case 3:
//                 UpdateDescription();
//                 break;
//             case 4:
//                 sessionManager.LogoutUser();
//                 break;
//             case 5:
//                 DeleteAccount();
//                 break;
//             case 6:
//                 return;
//             default:    
//                 Console.WriteLine("Invalid option. Please try again.");
//                 break;
//         };
//     }

//     /// <summary>
//     /// Allows the user to perform various actions on themselves
//     /// </summary>
//     private static void SetUserManagementOptions() {
//         List<string> userManagementOptions = new List<string>() {
//             "View Details",
//             "Update password",
//             "Update description",
//             "Log out",
//             "Delete account",
//             "Go back"
//         };
//         consoleDisplay.Options = userManagementOptions;
//     }

//     /// <summary>
//     /// Prints the user info
//     /// </summary>
//     private static void ViewUserDetails() {
//         consoleDisplay.ClearScreen();
//         User activeUser = sessionManager.ActiveUser;
//         if(activeUser.GetType().Name == "Employee") {
//             Employee emp = (Employee)activeUser;
//             string workTimes = "";
//             foreach(WorkTime wt in emp.WorkingHours) workTimes += $"\n{wt.ToString()}\n";
//             PrintAndSleep(emp.ToString() + workTimes, 3500);
//         }
//         else {
//             PrintAndSleep(sessionManager.ActiveUser.ToString(), 3500);
//         }
//     }

//     /// <summary>
//     /// Updates the password of the current user
//     /// </summary>
//     private static void UpdatePassword() {
//         consoleDisplay.ClearScreen();
//         Console.WriteLine("Input new password (q to go back): ");
//         string newPasswordString = Console.ReadLine();
//         if(newPasswordString.ToLower() == "q") return;
//         (byte[] hash, byte[] salt) passwordHash = authenticator.HashPassword(newPasswordString);
//         Password newPassword = new Password(sessionManager.ActiveUser.Id, passwordHash.hash, passwordHash.salt);
//         userManagement.UpdatePassword(sessionManager.ActiveUser.Id, newPassword);
//     }

//     /// <summary>
//     /// Updates the description of the current user
//     /// </summary>
//     private static void UpdateDescription() {
//         consoleDisplay.ClearScreen();
//         Console.WriteLine("Input new description [<=150] (q to go back): ");
//         string newDescription = Console.ReadLine();
//         if(newDescription.ToLower() == "q") return;
//         sessionManager.ActiveUser.Description = newDescription;
//     }

//     /// <summary>
//     /// Deletes the users account
//     /// </summary>
//     private static void DeleteAccount() {
//         userManagement.DeleteUser(sessionManager.ActiveUser);
//         sessionManager.LogoutUser();
//     }

//     /// <summary>
//     /// Shows the event management screen
//     /// </summary>
//     private static void ShowEventManagementScreen() {
//         bool isClient = sessionManager.ActiveUser.GetType() == typeof(Client);
//         int numOptions = isClient ? 4 : 10;
//         consoleDisplay.ClearScreen();
//         SetEventManagementOptions();
//         SetValidOptions(numOptions);
//         Console.WriteLine(consoleDisplay.DisplayOptions());
//         Console.WriteLine("\nPlease select an option: ");
//         HandleInputForEventManagement(isClient);
//     }

//     /// <summary>
//     /// Handles the user input for event management
//     /// </summary>
//     /// <param name="isClient">Checks to see if they are a client or not, as clients and employees have different capabilities</param>
//     private static void HandleInputForEventManagement(bool isClient) {
//         switch(GetValidInput()) {
//             case 1:
//                 ViewEvents();
//                 break;
//             case 2:
//                 ViewEventsOfEmployee();
//                 break;
//             case 3:
//                 if(isClient) AddEvent();
//                 else MarkEventAsActive();
//                 break;
//             case 4:
//                 if(isClient) return;
//                 else AssignToEvent();
//                 break;
//             // Client cannot do anything past case 4
//             case 5:
//                 RemoveEmployeeFromEvent();
//                 break;
//             case 6:
//                 ViewAllEventsWithResourceId();
//                 break;
//             case 7:
//                 ViewEventsInSpecificRange();
//                 break;
//             case 8:
//                 GetSpecificEvent();
//                 break;
//             case 9:
//                 MarkEventAsComplete();
//                 break;
//             case 10:
//                 return;            
//             default:    
//                 Console.WriteLine("Invalid option. Please try again.");
//                 break;
//         };
//     }

//     /// <summary>
//     /// Allows the user to manage events
//     /// </summary>
//     private static void SetEventManagementOptions() {
//         List<string> eventManagementOptions = new List<string>() {
//             "View Events",
//             "View Events of an employee (with Id)"
//         };
//         if(sessionManager.ActiveUser.GetType() == typeof(Client)) {
//             eventManagementOptions.Add("Add Event");
//         }
//         else {
//             eventManagementOptions.Add("Mark an Event as active");
//             eventManagementOptions.Add("Assign Yourself to an Event");
//             eventManagementOptions.Add("Remove current Employee from an Event");
//             eventManagementOptions.Add("View all Events requiring a specific Resource");
//             eventManagementOptions.Add("View all Events that lie in a specific Range");
//             eventManagementOptions.Add("Get specific Event (with Id)");
//             eventManagementOptions.Add("Mark an Event as completed (with Id)");
//         }
//         eventManagementOptions.Add("Go Back");
//         consoleDisplay.Options = eventManagementOptions;
//     }

//     /// <summary>
//     /// Adds event management options that are only available for employees and admins
//     /// </summary>
//     /// <param name="eventManagementOptions">The list of options</param>
//     private static void AddEventManagementOptionsForEmployees(List<string> eventManagementOptions) {
//         eventManagementOptions.Add("Mark an Event as active");
//         eventManagementOptions.Add("Assign Yourself to an Event");
//         eventManagementOptions.Add("Remove current Employee from an Event");
//         eventManagementOptions.Add("View all Events requiring a specific Resource");
//         eventManagementOptions.Add("View all Events that lie in a specific Range");
//         eventManagementOptions.Add("Get specific Event (with Id)");
//         eventManagementOptions.Add("Mark an Event as completed (with Id)");
//     }

//     /// <summary>
//     /// Views all the events
//     /// </summary>
//     private static void ViewEvents() {
//         consoleDisplay.ClearScreen();
//         PrintAndSleep(eventManager.ToString(), 2000);
//     }

//     /// <summary>
//     /// Views the events of an employee
//     /// </summary>
//     private static void ViewEventsOfEmployee() {
//         consoleDisplay.ClearScreen();
//         Console.WriteLine("Enter the id of the employee you want to see the events of:");
//         string employeeId = Console.ReadLine();
//         List<Event> employeeEvents = eventManager.ViewEmployeeEvents(employeeId.ToUpper());
//         foreach(Event @event in employeeEvents) {
//             Console.WriteLine("\n\n" + @event.ToString());
//         }
//         consoleDisplay.Sleep(5000);
//     } 

//     /// <summary>
//     /// Adds an event to the event manager with values received from the user
//     /// </summary>
//     private static void AddEvent() {
//         consoleDisplay.ClearScreen();
//         try {
//             bool isLocal;
//             string location = "";
//             Console.WriteLine("Is the event local to dawson cegep? (y/n):");
//             isLocal = CheckYesNoAnswer(Console.ReadLine());
//             if(!isLocal) {
//                 Console.WriteLine("Write the location that this event is needed at: ");
//                 location = Console.ReadLine();
//             }
//             Task task = GetTaskForEvent();
//             Console.WriteLine("Write the description of the task: ");
//             string description = Console.ReadLine();
//             if(!isLocal) AddNonLocalEvent(task, description, location);
//             else AddLocalEvent(task, description);
//         }
//         catch(FormatException) {
//             PrintAndSleep("Wrong format for date", 2000);
//         }
//         catch(ArgumentException e) {
//             PrintAndSleep(e.ToString(), 2000);
//         }
//     }

//     /// <summary>
//     /// Adds a local event to the event manager
//     /// </summary>
//     /// <param name="task">The task that is required</param>
//     /// <param name="description">The description of the event</param>
//     private static void AddLocalEvent(Task task, string description) {
//         eventManager.AddEvent(sessionManager.ActiveUser,new Event( 
//         sessionManager.ActiveUser.Id, task, description, "ToDo"));
//     }

//     /// <summary>
//     /// Adds a non local event to the event manager
//     /// </summary>
//     /// <param name="task">The task that is required</param>
//     /// <param name="description">The description of the event</param>
//     /// <param name="location">The location of the event</param>
//     private static void AddNonLocalEvent(Task task, string description, string location) {
//         eventManager.AddEvent(sessionManager.ActiveUser, new RemoteEvent( 
//         sessionManager.ActiveUser.Id, task, description, location, "ToDo"));
//     }

//     /// <summary>
//     /// Checks if the user input "y" or not
//     /// </summary>
//     /// <param name="input">User input</param>
//     /// <returns>True if the user input "y", false if not</returns>
//     private static bool CheckYesNoAnswer(string input) => input.Trim().ToLower() == "y";

//     /// <summary>
//     /// Gets the task needed for an event
//     /// </summary>
//     /// <returns>The task</returns>
//     /// <exception cref="ArgumentException">If the user types in an invalid input</exception>
//     private static Task GetTaskForEvent() {
//         const int NUM_TASKS = 4;
//         SetValidOptions(NUM_TASKS);
//         consoleDisplay.Options = new List<string>() {
//             "Setup",
//             "Repair",
//             "Maintenance",
//             "Installation"
//         };
//         Console.WriteLine("What task do you need for this event?: ");
//         Console.WriteLine(consoleDisplay.DisplayOptions());
//         return GetValidInput() switch {
//             1 => new SetupTask(),
//             2 => new RepairTask(),
//             3 => new MaintenanceTask(GetMaintainType()),
//             4 => new InstallationTask(),
//             _ => throw new ArgumentException("Invalid input.")
//         };
//     } 

//     /// <summary>
//     /// Gets the maintain type needed to create a maintenance task
//     /// </summary>
//     /// <returns>The maintain type</returns>
//     /// <exception cref="ArgumentException">If the user types in an invalid input</exception>
//     private static MaintainType GetMaintainType() {
//         const int NUM_TASKS = 2;
//         SetValidOptions(NUM_TASKS);
//         consoleDisplay.Options = new List<string>() {
//             "Applying Thermal Paste",
//             "Performing Deep Clean"
//         };
//         Console.WriteLine("\nInput the type of maintenance required");
//         Console.WriteLine(consoleDisplay.DisplayOptions());
//         return GetValidInput() switch {
//             1 => MaintainType.ApplyThermalPaste,
//             2 => MaintainType.DeepClean,
//             _ => throw new ArgumentException("Invalid input."),
//         };
//     }

//     /// <summary>
//     /// Allows an employee to mark an event as active
//     /// </summary>
//     private static void MarkEventAsActive() {
//         try {
//             string eventId = GetEventId();
//             List<Resource> resources = GetResourcesForEvent();
//             WorkTime workTime = GetWorkTime();
//             eventManager.MarkEventAsActive(sessionManager.ActiveUser, eventId, resources, workTime);
//         }
//         catch(FormatException e) {
//             PrintAndSleep("Incorrect format for date", 2000);
//         }
//         catch(Exception e) {
//             PrintAndSleep(e.ToString(), 2000);
//         }
//     }

//     /// <summary>
//     /// Prompts an employee and allows them to get an event id
//     /// </summary>
//     /// <returns>Event id</returns>
//     private static string GetEventId() {
//         ViewEvents();
//         Console.WriteLine("Type in the event Id that you would like to mark as active: ");
//         return Console.ReadLine();
//     }

//     /// <summary>
//     /// Gets the resources needed for an event
//     /// </summary>
//     /// <returns>A list of resources</returns>
//     private static List<Resource> GetResourcesForEvent() {
//         List<Resource> resources = new List<Resource>();
//         try {
//             bool hasExited = false;
//             while(!hasExited) {
//                 hasExited = GetResourcesProcedure(resources);
//             }
//         }
//         catch(FormatException) {
//             PrintAndSleep("An invalid option was inputted", 2000);
//         }
//         catch(ArgumentException e) {
//             PrintAndSleep(e.ToString(), 2000);
//         }
//         return resources;
//     }

//     /// <summary>
//     /// Performs the procedure that gets the resources for an event
//     /// </summary>
//     /// <param name="resources">The list of resources that a resource will be added to</param>
//     /// <returns>If the user has exited or not</returns>
//     /// <exception cref="ArgumentException">Thrown when the user inputs an invalid choice</exception>
//     private static bool GetResourcesProcedure(List<Resource> resources) {
//         SetValidOptions(resourceManager.Resources.Count);
//         consoleDisplay.Options = GetResourceOptions();
//         if(options.Count == 0) return true;
//         Console.WriteLine("Choose which resource you need for the event (q to quit): ");
//         Console.WriteLine(consoleDisplay.DisplayOptions());
//         string choice = Console.ReadLine();
//         if(choice.ToLower() == "q") return true;
//         int choiceInt = int.Parse(choice);
//         if(!options.Contains(choiceInt)) throw new ArgumentException("Not a valid choice");
//         Resource chosenResource = resourceManager.Resources[choiceInt-1];
//         resources.Add(chosenResource);
//         resourceManager.Resources.Remove(chosenResource);
//         return false;
//     }

//     /// <summary>
//     /// Gets a string list of the resources available in the resource manager
//     /// </summary>
//     /// <returns>List of string representations of the resources</returns>
//     private static List<string> GetResourceOptions() {
//         List<string> resources = new();
//         foreach(Resource resource in resourceManager.Resources) resources.Add(resource.ToString());
//         return resources; 
//     }

//     /// <summary>
//     /// Gets the work time needed for an event
//     /// </summary>
//     /// <returns>WorkTime</returns>
//     private static WorkTime GetWorkTime() {
//         consoleDisplay.ClearScreen();
//         Console.WriteLine("Input the start time in UTC (yyyy/mm/ddThh:mm:ss): ");
//         DateTime startDate = DateTime.Parse(Console.ReadLine());

//         Console.WriteLine("Input the end time in UTC  [Same date as start date] (yyyy/mm/ddThh:mm:ss): ");
//         DateTime endDate = DateTime.Parse(Console.ReadLine());
        
//         return new WorkTime(startDate, endDate);
//     }

//     /// <summary>
//     /// Allows a user to assign themselves to an event
//     /// </summary>
//     private static void AssignToEvent() {
//         try {
//             string eventId = GetEventId();
//             eventManager.ChangeEventAsignee(sessionManager.ActiveUser, eventId);
//         }
//         catch (Exception e) {
//             PrintAndSleep(e.ToString(), 2000);
//         }
//     }

//     /// <summary>
//     /// Allows an employee to remove an assignee from an event
//     /// </summary>
//     private static void RemoveEmployeeFromEvent() {
//         try {
//             string eventId = GetEventId();
//             eventManager.RemoveCurrentEmployeeFromEvent(sessionManager.ActiveUser, eventId);
//         }
//         catch (Exception e) {
//             PrintAndSleep(e.ToString(), 2000);
//         }
//     }
    
//     /// <summary>
//     /// Prints all the events that are using a resource with a specific Id
//     /// </summary>
//     private static void ViewAllEventsWithResourceId() {
//         try {
//             consoleDisplay.ClearScreen();
//             Console.WriteLine("Input the id of the resource");
//             string resourceId = Console.ReadLine();
//             List<Event> events = eventManager.ViewResourceEvents(sessionManager.ActiveUser, resourceId);
//             consoleDisplay.ClearScreen();
//             foreach(Event e in events) {
//                 Console.WriteLine(e);
//             }
//             consoleDisplay.Sleep(5000);
//         }
//         catch (Exception e) {
//             PrintAndSleep(e.ToString(), 2000);
//         }
//     }

//     /// <summary>
//     /// Prints all the events that are occurring in a given range of time
//     /// </summary>
//     private static void ViewEventsInSpecificRange() {
//         try {
//             consoleDisplay.ClearScreen();
//             WorkTime workTime = GetWorkTime();
//             List<Event> events = eventManager.ViewEventsInDateRange(sessionManager.ActiveUser, workTime);
//             consoleDisplay.ClearScreen();
//             foreach(Event e in events) {
//                 Console.WriteLine(e);
//             }
//             consoleDisplay.Sleep(5000);
//         }
//         catch (Exception e) {
//             PrintAndSleep(e.ToString(), 2000);
//         }
//     }

//     /// <summary>
//     /// Gets a specific event given an event id
//     /// </summary>
//     private static void GetSpecificEvent() {
//         try {
//             consoleDisplay.ClearScreen();
//             Console.WriteLine("Input the id of the event");
//             string eventId = Console.ReadLine();
//             Event @event = eventManager.GetSpecificEvent(sessionManager.ActiveUser, eventId);
//             consoleDisplay.ClearScreen();
//             PrintAndSleep(@event.ToString(), 5000);
//         }
//         catch (Exception e) {
//             PrintAndSleep(e.ToString(), 2000);
//         }
//     }

//     /// <summary>
//     /// Marks an event as complete
//     /// </summary>
//     private static void MarkEventAsComplete() {
//         try {
//             consoleDisplay.ClearScreen();
//             Console.WriteLine("Input the id of the event that will be set to complete");
//             string eventId = Console.ReadLine();
//             eventManager.MarkEventAsCompleted(sessionManager.ActiveUser, eventId);
//         }
//         catch (Exception e) {
//             PrintAndSleep(e.ToString(), 2000);
//         }
//     }

// }