namespace ITDesk;

/// <summary>
/// Author: Tin Tran
/// Class used to test the functionality of the Resource Manager class
/// </summary>
[TestClass]
public class ResourceManagerTests {
    /// <summary>
    /// Tests if the GetResource method successfully returns a resource that is in a list given when its id
    /// </summary>
    [TestMethod]
    public void Successfully_Get_Resources(){}

    /// <summary>
    /// Tests if the GetResource method returns null when given the id of a resource that is NOT in the list of resources
    /// </summary>
    [TestMethod]
    public void Get_Resources_When_Resource_Not_In_List(){}

    /// <summary>
    /// Tests the InsertResource method to see if a new resource is added to the resources list if the given user is an admin
    /// </summary>
    [TestMethod]
    public void Insert_Resource_Successfully_As_Admin(){}

    /// <summary>
    /// Tests the InsertResource method to see if a new resource is added to the resources list if the given user is an employee
    /// </summary>
    [TestMethod]
    public void Insert_Resource_Successfully_As_Employee(){}

    /// <summary>
    /// Tests that the InsertResource method throws an argument exception when the given user is just a regular user and not an employee/admin
    /// </summary>
    [TestMethod]
    public void Insert_Resource_Successfully_As_Regular_User(){}

    /// <summary>
    /// Tests the GetCopyOfResources method to see if the copy returned contains the same resources as the actual list of resources
    /// </summary>
    [TestMethod]
    public void Get_Copy_Of_Resources(){}
}