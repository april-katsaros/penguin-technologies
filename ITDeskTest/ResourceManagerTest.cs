using ITDesk;
using ITDesk.ResourceClasses;
using ITDesk.UserClasses;
using Moq;
using Microsoft.EntityFrameworkCore;
using ITDesk.DatabaseClasses;

namespace ITDeskTest;

/// <summary>
/// Author: Tin Tran
/// Class used to test the functionality of the Resource Manager class
/// </summary>
[TestClass]
public class ResourceManagerTests
{

    /// <summary>
    /// Creates a mock resource manager with a list of resources to test the functionality of the ResourceManager class
    /// </summary>
    /// <param name="resources">The list of resources to be used in the tests</param>
    /// <returns>Returns the mock resource manager</returns>
    private ResourceManager GetMockResourceManager(Mock<DbSet<Resource>> resourceMockSet, Mock<ITDeskContext> mockContext, List<Resource> resources)
    {

        var resourceData = resources.AsQueryable();

        resourceMockSet.As<IQueryable<Resource>>().Setup(m => m.Provider).Returns(resourceData.Provider);
        resourceMockSet.As<IQueryable<Resource>>().Setup(m => m.Expression).Returns(resourceData.Expression);
        resourceMockSet.As<IQueryable<Resource>>().Setup(m => m.ElementType).Returns(resourceData.ElementType);
        resourceMockSet.As<IQueryable<Resource>>().Setup(m => m.GetEnumerator()).Returns(resourceData.GetEnumerator());

        mockContext.Setup(m => m.Resources).Returns(resourceMockSet.Object);

        ProductInfo p1 = new ProductInfo(Product.CompressedAir, 5);
        ProductInfo p2 = new ProductInfo(Product.IsopropylAlcohol, 10);
        List<ProductInfo> products = new List<ProductInfo> { p1, p2 };

        var productInfoMockSet = new Mock<DbSet<ProductInfo>>();
        var productInfoData = products.AsQueryable();

        productInfoMockSet.As<IQueryable<ProductInfo>>().Setup(m => m.Provider).Returns(productInfoData.Provider);
        productInfoMockSet.As<IQueryable<ProductInfo>>().Setup(m => m.Expression).Returns(productInfoData.Expression);
        productInfoMockSet.As<IQueryable<ProductInfo>>().Setup(m => m.ElementType).Returns(productInfoData.ElementType);
        productInfoMockSet.As<IQueryable<ProductInfo>>().Setup(m => m.GetEnumerator()).Returns(productInfoData.GetEnumerator());

        mockContext.Setup(m => m.ProductInfos).Returns(productInfoMockSet.Object);

        return new ResourceManager(mockContext.Object);
    }

    /// <summary>
    /// Generates a list of resources to be used in the tests
    /// </summary>
    /// <returns>The list of resources</returns>
    private List<Resource> GetTestResources()
    {
        ProductInfo p1 = new ProductInfo(Product.CompressedAir, 5);
        ProductInfo p2 = new ProductInfo(Product.IsopropylAlcohol, 10);
        List<Resource> resources = new List<Resource>();
        resources.Add(new CarResource("TestCarResource", 50.0, 5));
        resources.Add(new CleaningResource("TestCleaningResource", new List<ProductInfo> {
            p1,
            p2
        }));
        resources.Add(new ToolKitResource("TestToolkitResource", new List<Tool> {
            Tool.Hammer,
            Tool.PhillipsHeadScrewDriver
        }));

        return resources;
    }

    /// <summary>
    /// Tests if the GetResource method successfully returns a resource that is in the database when given its id
    /// </summary>
    [TestMethod]
    public void TestGetResource()
    {
        var mockSet = new Mock<DbSet<Resource>>();
        var mockContext = new Mock<ITDeskContext>();
        List<Resource> testResources = GetTestResources();

        ResourceManager rm = GetMockResourceManager(mockSet, mockContext, testResources);

        Resource resource = rm.GetResource(testResources[0].Id);
        Assert.IsNotNull(resource, "The resource should not be null since it is in the list.");
        Assert.AreEqual(testResources[0].Id, resource.Id, "The resource returned should be the same as the one in the list.");
    }

    /// <summary>
    /// Tests if the GetResource method returns null when given the id of a resource that is NOT stored in the database
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "The resource should not be null since it is not in the list.")]
    public void TestGetResource_NotInList()
    {
        var mockSet = new Mock<DbSet<Resource>>();
        var mockContext = new Mock<ITDeskContext>();
        List<Resource> testResources = GetTestResources();

        ResourceManager rm = GetMockResourceManager(mockSet, mockContext, testResources);

        Resource resource = rm.GetResource("FakeId");
    }

    /// <summary>
    /// Tests if the GetResources method successfully returns the list of resources that is stored in the database
    /// </summary>
    [TestMethod]
    public void TestGetResources()
    {
        var mockSet = new Mock<DbSet<Resource>>();
        var mockContext = new Mock<ITDeskContext>();
        List<Resource> testResources = GetTestResources();

        ResourceManager rm = GetMockResourceManager(mockSet, mockContext, testResources);

        List<Resource> resources = rm.GetResources();

        Assert.AreEqual(testResources.Count, resources.Count, "The amount of resources should be the same as the amount of resources in the list.");
        Assert.AreEqual(testResources[0].Id, resources[0].Id, "The first resource should be the same as the one in the list.");
        Assert.AreEqual(testResources[1].Id, resources[1].Id, "The second resource should be the same as the one in the list.");
        Assert.AreEqual(testResources[2].Id, resources[2].Id, "The third resource should be the same as the one in the list.");
    }

    /// <summary>
    /// Tests the InsertResource method to see if a new resource is added to the database if the given user is an admin
    /// </summary>
    [TestMethod]
    public void TestInsertResource_Admin()
    {
        var mockSet = new Mock<DbSet<Resource>>();
        var mockContext = new Mock<ITDeskContext>();
        List<Resource> testResources = GetTestResources();
        ResourceManager rm = GetMockResourceManager(mockSet, mockContext, testResources);
        Resource resource = new CarResource("TestCarResource", 50.0, 5);
        User admin = new Admin("testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test admin");

        rm.InsertResource(admin, resource);

        mockSet.Verify(m => m.Add(It.IsAny<Resource>()), Times.Once());
        mockContext.Verify(m => m.SaveChanges(), Times.Once());
    }

    /// <summary>
    /// Tests the InsertResource method to see if a new resource is added to the database if the given user is an employee
    /// </summary>
    [TestMethod]
    public void TestInsertResource_Employee()
    {
        var mockSet = new Mock<DbSet<Resource>>();
        var mockContext = new Mock<ITDeskContext>();
        List<Resource> testResources = GetTestResources();
        ResourceManager rm = GetMockResourceManager(mockSet, mockContext, testResources);
        Resource resource = new CarResource("TestCarResource", 50.0, 5);
        User employee = new Employee("testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test employee",
        new List<ITDesk.EventClasses.Task>(), new List<WorkTime>(), new List<Review>());

        rm.InsertResource(employee, resource);

        mockSet.Verify(m => m.Add(It.IsAny<Resource>()), Times.Once());
        mockContext.Verify(m => m.SaveChanges(), Times.Once());
    }

    /// <summary>
    /// Tests that the InsertResource method throws an argument exception when the given user is just a client and not an employee/admin
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "A client should not be able to insert a resource")]
    public void TestInsertResource_Client()
    {
        var mockSet = new Mock<DbSet<Resource>>();
        var mockContext = new Mock<ITDeskContext>();
        List<Resource> testResources = GetTestResources();
        ResourceManager rm = GetMockResourceManager(mockSet, mockContext, testResources);
        Resource resource = new CarResource("TestCarResource", 50.0, 5);
        User client = new Client("testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test client");

        rm.InsertResource(client, resource);
    }

    /// <summary>
    /// Tests the DeleteResource method to see if a resource is deleted from the database if the given user is an admin
    /// </summary>
    [TestMethod]
    public void TestDeleteResource_Admin()
    {
        var mockSet = new Mock<DbSet<Resource>>();
        var mockContext = new Mock<ITDeskContext>();
        List<Resource> testResources = GetTestResources();
        ResourceManager rm = GetMockResourceManager(mockSet, mockContext, testResources);
        User admin = new Admin("testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test admin");

        rm.DeleteResource(admin, testResources[0].Id);

        mockSet.Verify(m => m.Remove(It.IsAny<Resource>()), Times.Once());
        mockContext.Verify(m => m.SaveChanges(), Times.Once());
    }

    /// <summary>
    /// Tests the DeleteResource method to see if a resource is deleted from the database if the given user is an employee
    /// </summary>
    [TestMethod]
    public void TestDeleteResource_Employee()
    {
        var mockSet = new Mock<DbSet<Resource>>();
        var mockContext = new Mock<ITDeskContext>();
        List<Resource> testResources = GetTestResources();
        ResourceManager rm = GetMockResourceManager(mockSet, mockContext, testResources);
        User employee = new Employee("testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test employee",
        new List<ITDesk.EventClasses.Task>(), new List<WorkTime>(), new List<Review>());

        rm.DeleteResource(employee, testResources[0].Id);

        mockSet.Verify(m => m.Remove(It.IsAny<Resource>()), Times.Once());
        mockContext.Verify(m => m.SaveChanges(), Times.Once());
    }

    /// <summary>
    /// Tests that the delete resource method throws an argument exception when the id of the resource to be deleted is not in the database
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "The resource should not be able to be deleted if it is not in the database.")]
    public void TestDeleteResource_NotInList()
    {
        var mockSet = new Mock<DbSet<Resource>>();
        var mockContext = new Mock<ITDeskContext>();
        List<Resource> testResources = GetTestResources();
        ResourceManager rm = GetMockResourceManager(mockSet, mockContext, testResources);
        User admin = new Admin("testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test admin");

        rm.DeleteResource(admin, "FakeId");
    }

    /// <summary>
    /// Tests that the DeleteResource method throws an argument exception when the given user is just a client and not an employee/admin
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "A client should not be able to delete a resource")]
    public void TestDeleteResource_Client()
    {
        var mockSet = new Mock<DbSet<Resource>>();
        var mockContext = new Mock<ITDeskContext>();
        List<Resource> testResources = GetTestResources();
        ResourceManager rm = GetMockResourceManager(mockSet, mockContext, testResources);
        User client = new Client("testId", "testUser", "test", "user", "he/him", new DateTime(2006, 4, 6), "Test client");

        rm.DeleteResource(client, testResources[0].Id);
    }

}