using ITDesk;
using ITDesk.DataLoadingClasses;
using ITDesk.EventClasses;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;

namespace ITDeskTest;

/// <summary>
/// Author: Khymari Sandy (Import), Tin Tran (Export)
/// Class used to test the functionality of the FileLoader class
/// </summary>
[TestClass]
public class FileLoaderTest
{/*

    /// <summary>
    /// Author: Khymari Sandy
    /// Tests the load users method to ensure that the users are loaded correctly from the json file
    /// </summary>
    [TestMethod]
    public void TestLoadUsers()
    {
        IDataManager loader = new TestFileLoader();
        List<User> users = loader.LoadUsers();
        string desired = 
            "CoolGuy1, Thomas Andy (he/him) - Someone who frequently needs IT help, wants to set up a server for minecraft";
        string result = users[0].ToString();
        Assert.AreEqual(desired, result);
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// Tests the load resources method to ensure that the resources are loaded correctly from the json file
    /// </summary>
    [TestMethod]
    public void TestLoadResources()
    {
        IDataManager loader = new TestFileLoader();
        List<Resource> resources = loader.LoadResources();
        string desired =
            "Id = TKR01\nName = The very first toolkit\nPhillipsHeadScrewDriver\nZipTies\nHammer\nPowerDrill";
        string result = resources[0].ToString();
        Assert.AreEqual(desired, result);
    }

    /// <summary>
    /// Author: Khymari Sandy
    /// Tests the load events method to ensure that the events are loaded correctly from the json file
    /// </summary>
    [TestMethod]
    public void TestLoadEvents()
    {
        IDataManager loader = new TestFileLoader();
        List<Event> events = loader.LoadEvents();
        string desired = "------ Completed Event ------\n" +
                         "\tId: E001\n" +
                         "\tDate: 2025-04-01 10:00:00 - 2025-04-01 13:00:00\n" +
                         "\tClient: UC001\n" +
                         "\tEmployee: UE001\n" +
                         "\tAddress: 3905 Edouard Montpetit Blvd, Montreal, QC H3T 1L1\n" +
                         "\tTask Type: Setup Task\n" +
                         "\tPayment Type: Hourly\n" +
                         "\tResources: CAR01\n" +
                         "\tDescription: Need help with my minecraft servers\n" +
                         "\tDuration: 14 mins\n" +
                         "\tDistance: 4919m";
        string result = events[0].ToString();
        Assert.AreEqual(desired, result);
    }

    /// <summary>
    /// Author: Tin Tran
    /// Tests the export users method to ensure that the users are exported correctly to the json file
    /// </summary>
    [TestMethod]
    public void TestExportUsers() {
        IDataManager loader = new TestFileLoader();
        List<User> users = new List<User>();
        addTestUsers(users);
        loader.ExportUsers(users);
        var lines = File.ReadAllLines(TestFileLoader.UsersLocation);
        CollectionAssert.AreEqual(GetExpectedUserLines(), lines, "Users were not exported correctly");
    }

    /// <summary>
    /// Author: Tin Tran
    /// Adds test users to the list of users for testing purposes
    /// </summary>
    /// <param name="users">The list that will be populated with test values</param>
    private void addTestUsers(List<User> users) {
        Client client1 = new Client("UC001", "CoolGuy1", "Thomas", "Andy", "he/him", new DateTime(2003, 2, 1), "Someone who frequently needs IT help, wants to set up a server for minecraft");
        users.Add(client1);
        users.Add(new Client("UC002", "RadGal42", "Margaret", "Jones", "she/her", new DateTime(2004, 10, 5), "Wazzzz poppin!!!!"));
        users.Add(new Admin("UA001", "SeriousDude01", "John", "Pork", "they/them", new DateTime(1995, 6, 22), "The big boss of bosses"));
        users.Add(new Employee("UE001", "BigBrainGrad", "Tin", "Ran", "he/him", new DateTime(2006, 2, 18), "Genius since birth", 
        new List<ITDesk.EventClasses.Task>(){new InstallationTask(), new MaintenanceTask(MaintainType.DeepClean), new MaintenanceTask(MaintainType.ApplyThermalPaste), new SetupTask()},
        new List<WorkTime>(){new WorkTime(new DateTime(2025, 4, 1, 8, 0, 0), new DateTime(2025, 4, 1, 17, 0, 0)), new WorkTime(new DateTime(2025, 4, 5, 8, 30, 0), new DateTime(2025, 4, 5, 17, 30, 0))},
        new List<Review>(){new Review("UC001", "This dude got all my minecraft servers working perfectly!", 5, "id")}));
    }

    /// <summary>
    /// Author: Tin Tran
    /// Returns the expected lines of the json file after exporting the users
    /// String list generated from ChatGPT
    /// </summary>
    /// <returns>String array with each expected line as a separate entry</returns>
    private string[] GetExpectedUserLines() {
        return new string[] 
        {
            "[",
            "  {",
            "    \"usertype\": \"Client\",",
            "    \"_id\": \"UC001\",",
            "    \"Username\": \"CoolGuy1\",",
            "    \"FirstName\": \"Thomas\",",
            "    \"LastName\": \"Andy\",",
            "    \"Pronouns\": \"he/him\",",
            "    \"_dateOfBirth\": \"2003-02-01T00:00:00\",",
            "    \"Description\": \"Someone who frequently needs IT help, wants to set up a server for minecraft\"",
            "  },",
            "  {",
            "    \"usertype\": \"Client\",",
            "    \"_id\": \"UC002\",",
            "    \"Username\": \"RadGal42\",",
            "    \"FirstName\": \"Margaret\",",
            "    \"LastName\": \"Jones\",",
            "    \"Pronouns\": \"she/her\",",
            "    \"_dateOfBirth\": \"2004-10-05T00:00:00\",",
            "    \"Description\": \"Wazzzz poppin!!!!\"",
            "  },",
            "  {",
            "    \"usertype\": \"Admin\",",
            "    \"_id\": \"UA001\",",
            "    \"Username\": \"SeriousDude01\",",
            "    \"FirstName\": \"John\",",
            "    \"LastName\": \"Pork\",",
            "    \"Pronouns\": \"they/them\",",
            "    \"_dateOfBirth\": \"1995-06-22T00:00:00\",",
            "    \"Description\": \"The big boss of bosses\"",
            "  },",
            "  {",
            "    \"usertype\": \"Employee\",",
            "    \"_id\": \"UE001\",",
            "    \"Username\": \"BigBrainGrad\",",
            "    \"FirstName\": \"Tin\",",
            "    \"LastName\": \"Ran\",",
            "    \"Pronouns\": \"he/him\",",
            "    \"_dateOfBirth\": \"2006-02-18T00:00:00\",",
            "    \"Description\": \"Genius since birth\",",
            "    \"@specialties\": [",
            "      {",
            "        \"type\": \"Installation Task\"",
            "      },",
            "      {",
            "        \"type\": \"Maintenance Task\",",
            "        \"@maintainType\": 1",
            "      },",
            "      {",
            "        \"type\": \"Maintenance Task\",",
            "        \"@maintainType\": 0",
            "      },",
            "      {",
            "        \"type\": \"Setup Task\"",
            "      }",
            "    ],",
            "    \"@workingHours\": [",
            "      {",
            "        \"StartTime\": \"2025-04-01T08:00:00\",",
            "        \"EndTime\": \"2025-04-01T17:00:00\"",
            "      },",
            "      {",
            "        \"StartTime\": \"2025-04-05T08:30:00\",",
            "        \"EndTime\": \"2025-04-05T17:30:00\"",
            "      }",
            "    ],",
            "    \"@reviews\": [",
            "      {",
            "        \"Reviewer\": \"client\",",
            "        \"Text\": \"This dude got all my minecraft servers working perfectly!\",",
            "        \"StarRating\": 5.0",
            "      }",
            "    ]",
            "  }",
            "]"
        };
    }

    /// <summary>
    /// Author: Tin Tran
    /// Tests the export resources method to ensure that the resources are exported correctly to the json file
    /// </summary>
    [TestMethod]
    public void TestExportResources() {
        IDataManager loader = new TestFileLoader();
        List<Resource> resources = new List<Resource>();
        addTestResources(resources);
        loader.ExportResources(resources);
        var lines = File.ReadAllLines(TestFileLoader.ResourcesLocation);
        CollectionAssert.AreEqual(GetExpectedResourceLines(), lines, "Resources were not exported correctly");
    }

    /// <summary>
    /// Author: Tin Tran
    /// Adds test resources to the list of resources for testing purposes
    /// </summary>
    /// <param name="resources">The list that will hold the test resources</param>
    private void addTestResources(List<Resource> resources) {
        resources.Add(new ToolKitResource("TKR01", "The very first toolkit", new List<Tool>() { Tool.PhillipsHeadScrewDriver, Tool.ZipTies, Tool.Hammer, Tool.PowerDrill }));
        resources.Add(new CleaningResource("CLR01", "Gotta stay squeaky clean", new List<ProductInfo>(){
            new ProductInfo(Product.CompressedAir, 10),
            new ProductInfo(Product.IsopropylAlcohol, 80)
        }));
        resources.Add(new CarResource("CAR01", "Mazda 9999", new List<WorkTime>(){new WorkTime(new DateTime(2025, 4, 1, 10, 0, 0), new DateTime(2025, 4, 1, 13, 0, 0))}, 72.8, 5));
    }

    /// <summary>
    /// Author: Tin Tran
    /// Returns the expected lines of the json file after exporting the resources
    /// String list generated from ChatGPT
    /// </summary>
    /// <returns>Expected lines of the json file</returns>
    private string[] GetExpectedResourceLines() {
        return new string[]
        {
            "[",
            "  {",
            "    \"resourcetype\": \"ToolKitResource\",",
            "    \"Id\": \"TKR01\",",
            "    \"Name\": \"The very first toolkit\",",
            "    \"_tools\": [",
            "      \"PhillipsHeadScrewDriver\",",
            "      \"ZipTies\",",
            "      \"Hammer\",",
            "      \"PowerDrill\"",
            "    ]",
            "  },",
            "  {",
            "    \"resourcetype\": \"CleaningResource\",",
            "    \"Id\": \"CLR01\",",
            "    \"Name\": \"Gotta stay squeaky clean\",",
            "    \"@products\": [",
            "      {",
            "        \"@product\": 0,",
            "        \"@remainingAmount\": 10",
            "      },",
            "      {",
            "        \"@product\": 3,",
            "        \"@remainingAmount\": 80",
            "      }",
            "    ]",
            "  },",
            "  {",
            "    \"resourcetype\": \"CarResource\",",
            "    \"Id\": \"CAR01\",",
            "    \"Name\": \"Mazda 9999\",",
            "    \"AvailableGas\": 72.8,",
            "    \"GasConsumption\": 5.0,",
            "    \"@workTimes\": [",
            "      {",
            "        \"StartTime\": \"2025-04-01T10:00:00\",",
            "        \"EndTime\": \"2025-04-01T13:00:00\"",
            "      }",
            "    ]",
            "  }",
            "]"
        };
    }

    /// <summary>
    /// Author: Tin Tran
    /// Tests the export events method to ensure that the events are exported correctly to the json file
    /// </summary>
    [TestMethod]
    public void TestExportEvents() {
        IDataManager loader = new TestFileLoader();
        List<Event> events = new List<Event>();
        AddTestEvents(events);
        loader.ExportEvents(events);
        var lines = File.ReadAllLines(TestFileLoader.EventLocation);
        CollectionAssert.AreEqual(GetExpectedEventLines(), lines, "Events were not exported correctly");
    }

    /// <summary>
    /// Author: Tin Tran
    /// Adds test events to the list of events for testing purposes
    /// </summary>
    /// <param name="events">The list that will be populated with test values</param>
    private void AddTestEvents(List<Event> events) {
        MapsApi.RouteResult routeResult = new MapsApi.RouteResult{
            Duration = "14 mins",
            Distance = 4919
        };
        Event testEvent = new RemoteEvent("E001", "UC001", new SetupTask(), "Need help with my minecraft servers", "3905 Edouard Montpetit Blvd, Montreal, QC H3T 1L1",
        "Completed", "UE001", new WorkTime(new DateTime(2025, 4, 1, 10, 0, 0), new DateTime(2025, 4, 1, 13, 0, 0)), new List<string>(){"CAR01"}, routeResult);
        events.Add(testEvent);
    }

    /// <summary>
    /// Author: Tin Tran
    /// Returns the expected lines of the json file after exporting the events
    /// String list generated from ChatGPT
    /// </summary>
    /// <returns>Expected lines of the json file</returns>
    private string[] GetExpectedEventLines() {
        return new string[]
        {
            "[",
            "  {",
            "    \"_id\": \"E001\",",
            "    \"_isLocal\": false,",
            "    \"@task\": \"Setup Task\",",
            "    \"Employee\": \"UE001\",",
            "    \"_client\": \"UC001\",",
            "    \"_description\": \"Need help with my minecraft servers\",",
            "    \"Resources\": [",
            "      \"CAR01\"",
            "    ],",
            "    \"_location\": \"3905 Edouard Montpetit Blvd, Montreal, QC H3T 1L1\",",
            "    \"_routeResult\": {",
            "      \"Duration\": \"14 mins\",",
            "      \"Distance\": 4919",
            "    },",
            "    \"@date\": {",
            "      \"StartTime\": \"2025-04-01T10:00:00\",",
            "      \"EndTime\": \"2025-04-01T13:00:00\"",
            "    },",
            "    \"Status\": 2",
            "  }",
            "]"
        };
    }

    /// <summary>
    /// Author: Tin Tran
    /// Tests the export passwords method to ensure that the passwords are exported correctly to the json file
    /// </summary>
    [TestMethod]
    public void TestExportPasswords() {
        IDataManager loader = new TestFileLoader();
        List<Password> passwords = new List<Password>();
        Password p = AddTestPassword(passwords);
        loader.ExportPasswords(passwords);
        var lines = File.ReadAllLines(TestFileLoader.PasswordsLocation);
        CollectionAssert.AreEqual(GetExpectedPasswordsLines(Convert.ToBase64String(p.Hash), Convert.ToBase64String(p.Salt)), lines, "Passwords were not exported correctly");
    }

    /// <summary>
    /// Author: Tin Tran
    /// Adds a test password to the list of passwords for testing purposes
    /// </summary>
    /// <param name="passwords">The list that will hold the test password</param>
    /// <returns>The password that was added to the list</returns>
    private Password AddTestPassword(List<Password> passwords) {
        Authenticator a = new Authenticator();
        (byte[] hash, byte[] salt) = a.HashPassword("password123");
        Password p = new Password("UC001", hash, salt);
        passwords.Add(p);
        return p;
    }

    /// <summary>
    /// Author: Tin Tran
    /// Returns the expected lines of the json file after exporting the passwords
    /// </summary>
    /// <param name="hash">The hash that will be generated in string format</param>
    /// <param name="salt">The salt that will be generated in string format</param>
    /// <returns>Expected lines of the json file</returns>
    private string[] GetExpectedPasswordsLines(string hash, string salt) {
        return new string[]
        {
            "[",
            "  {",
            "    \"UserId\": \"UC001\",",
            $"    \"Hash\": \"{hash}\",",
            $"    \"Salt\": \"{salt}\"",
            "  }",
            "]"
        };
    }

    /// <summary>
    /// Author: Tin Tran
    /// Tests the load passwords method to ensure that the passwords are loaded correctly from the json file
    /// </summary>
    [TestMethod]
    public void TestLoadPasswords() {
        IDataManager loader = new TestFileLoader();
        List<Password> passwords = loader.LoadPasswords();
        string desired = 
            $"UserId: UC001, Hash: {Convert.ToBase64String(passwords[0].Hash)}, Salt: {Convert.ToBase64String(passwords[0].Salt)}";
        string result = passwords[0].ToString();
        Assert.AreEqual(desired, result, "The passwords were not loaded correctly");
    }
*/
}