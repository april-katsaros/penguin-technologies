namespace ITDeskTest;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to test the various specific functionalities of the event class
/// </summary>
[TestClass]
public class EventTest
{
    /// <summary>
    /// Tests the total cost of an event if the event does not need us to transport to the client
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestCalculateTotalCost_Local(){}
    
    /// <summary>
    /// Tests if the total cost of an event if the event requires the employee to transport to the client
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestCalculateTotalCost_Remote(){}
}