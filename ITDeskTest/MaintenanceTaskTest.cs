namespace ITDeskTest;

/// <summary>
/// Author: Khymari Sandy
/// This test class is used to test the functionalities of the maintenance task, and inevitably also tests ITask
/// </summary>
[TestClass]
public class MaintenanceTaskTest
{
    /// <summary>
    /// Tests if we can obtain the type of maintenance requested by the client in the task
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestRequest(){}
    
    /// <summary>
    /// Tests if we can get the list of needed cleaning resources for a given maintenance task
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestNeeededProducts(){}
    
    /// <summary>
    /// Tests if the name is correctly overriden
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestName(){}
    
    /// <summary>
    /// Tests if the payment type is correct, should always be HOURLY
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestPaymentType(){}
    
    /// <summary>
    /// Tests if we can obtain the correct price of maintenance task at a hourly rate
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestCalculateCost(){}
}