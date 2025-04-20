using ITDesk;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;

namespace ITDeskTest;

/// <summary>
/// Author: Tin Tran
/// Class used to test the functionality of the Resource Manager class
/// </summary>
[TestClass]
public class ResourceManagerTests {

    /// <summary>
    /// Returns a list of resources to be used for the tests
    /// </summary>
    /// <returns>List of sample resources</returns>
    private List<Resource> GetResources() {
        return new List<Resource>() {
            new CarResource("TestCarResource", 50.0, 5),
            new CleaningResource("TestCleaningResource", new List<ProductInfo>() {
                new ProductInfo(Product.CompressedAir, 5),
                new ProductInfo(Product.IsopropylAlcohol, 10)
            }),
            new ToolKitResource("TestToolkitResource", new List<Tool>() {
                Tool.Hammer,
                Tool.PhillipsHeadScrewDriver,
            }),
        };
    }
    
    /// <summary>
    /// Tests if the GetResource method successfully returns a resource that is in a list given when its id
    /// </summary>
    [TestMethod]
    public void TestGetResource() {
        CleaningResource testResource = new CleaningResource( "TestCleaningResource", new List<ProductInfo>() {
            new ProductInfo(Product.CompressedAir, 5),
            new ProductInfo(Product.IsopropylAlcohol, 10)
        });
        List<Resource> resources = new List<Resource>() {
            testResource,
            new ToolKitResource("TestToolkitResource", new List<Tool>() {
                Tool.Hammer,
                Tool.PhillipsHeadScrewDriver,
            })
        };
        ResourceManager rm = new ResourceManager(resources);
        string id = testResource.Id;
        Assert.AreEqual(testResource, rm.GetResource(id), "The resource returned should be the same as the one in the list.");
    }

    /// <summary>
    /// Tests if the GetResource method returns null when given the id of a resource that is NOT in the list of resources
    /// </summary>
    [TestMethod]
    public void TestGetResource_NotInList() {
        ResourceManager rm = new ResourceManager(GetResources());
        Assert.IsNull(rm.GetResource("NotInList"), "The resource returned should be null since it is not in the list.");
    }

    /// <summary>
    /// Tests the InsertResource method to see if a new resource is added to the resources list if the given user is an admin
    /// </summary>
    [TestMethod]
    public void TestInsertResource_Admin() {
        User admin = new Admin("testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test admin");
        ResourceManager rm = new ResourceManager(GetResources());
        rm.InsertResource(admin, new CarResource("TestCarResource", 50.0, 5));
    }

    /// <summary>
    /// Tests the InsertResource method to see if a new resource is added to the resources list if the given user is an employee
    /// </summary>
    [TestMethod]
    public void TestInsertResource_Employee() {
        User employee = new Employee("testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test employee",
        new List<ITDesk.EventClasses.Task>(), new List<WorkTime>(), new List<Review>());
        ResourceManager rm = new ResourceManager(GetResources());
        rm.InsertResource(employee, new CarResource("TestCarResource", 50.0, 5));
    }

    /// <summary>
    /// Tests that the InsertResource method throws an argument exception when the given user is just a client and not an employee/admin
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "A client should not be able to insert a resource")]
    public void TestInsertResource_Client() {
        User client = new Client("testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test client");
        ResourceManager rm = new ResourceManager(GetResources());
        rm.InsertResource(client, new CarResource("TestCarResource", 50.0, 5));
    }

    /// <summary>
    /// Tests the DeleteResource method to see if a resource is deleted from the resources list if the given user is an admin
    /// </summary>
    [TestMethod]
    public void TestDeleteResource_Admin() {
        User admin = new Admin("testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test admin");
        ResourceManager rm = new ResourceManager(GetResources());
        int expected = rm.Resources.Count-1;
        string id = rm.Resources[1].Id;
        rm.DeleteResource(admin, id);
        Assert.AreEqual(expected, rm.Resources.Count, "The resource should be deleted from the list of resources.");
    }

    /// <summary>
    /// Tests the DeleteResource method to see if a resource is deleted from the resources list if the given user is an employee
    /// </summary>
    [TestMethod]
    public void TestDeleteResource_Employee() {
        User employee = new Employee("testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test employee",
        new List<ITDesk.EventClasses.Task>(), new List<WorkTime>(), new List<Review>());
        ResourceManager rm = new ResourceManager(GetResources());
        int expected = rm.Resources.Count-1;
        string id = rm.Resources[1].Id;
        rm.DeleteResource(employee, id);
        Assert.AreEqual(expected, rm.Resources.Count, "The resource should be deleted from the list of resources.");
    }

    /// <summary>
    /// Tests that the delete resource method does not change the resources list when the resource to be deleted is not in the list
    /// </summary>
    [TestMethod]
    public void TestDeleteResource_NotInList() {
        User employee = new Employee("testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test employee",
        new List<ITDesk.EventClasses.Task>(), new List<WorkTime>(), new List<Review>());
        ResourceManager rm = new ResourceManager(GetResources());
        int expected = rm.Resources.Count;
        rm.DeleteResource(employee, "FakeId");
        Assert.AreEqual(expected, rm.Resources.Count, "The amount of resources should not change if the given id is not found in the resources list.");
    }

    /// <summary>
    /// Tests that the DeleteResource method throws an argument exception when the given user is just a client and not an employee/admin
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "A client should not be able to delete a resource")]
    public void TestDeleteResource_Client() {
        User client = new Client("testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test client");
        ResourceManager rm = new ResourceManager(GetResources());
        string id = rm.Resources[1].Id;
        rm.DeleteResource(client, id);
    }

    /// <summary>
    /// Tests the toString method to see if it returns the proper string representation of the resource manager
    /// </summary>
    [TestMethod]
    public void TestToString() {
        ResourceManager rm = new ResourceManager(GetResources());
        string idA = rm.Resources[0].Id;
        string idB = rm.Resources[1].Id;
        string idC = rm.Resources[2].Id;
        string expected = $"Id = {idA}\n"
                            + "Name = TestCarResource\n"
                            + "Available Gas = 50\n"
                            + "Gas Consumption = 5\n"
                            + $"\nId = {idB}\n"
                            + "Name = TestCleaningResource\n"
                            + "1) Product Type: CompressedAir, Amount Remaining: 5\n"
                            + "2) Product Type: IsopropylAlcohol, Amount Remaining: 10\n"
                            + $"\nId = {idC}\n"
                            + "Name = TestToolkitResource\n"
                            + "Hammer\n"
                            + "PhillipsHeadScrewDriver";
        Assert.AreEqual(expected, rm.ToString(), "The string representation of the resource manager should be the same as the expected string.");
    }

}