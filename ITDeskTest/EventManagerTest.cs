namespace ITDeskTest;

/// <summary>
/// Author: Khymari Sandy
/// This test class is used to test the various functionalities of the event manager
/// </summary>
[TestClass]
public class EventManagerTest
{
    /// <summary>
    /// Tests if we can successfully load the events that are in the database
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestLoadEventsFromDB(){}
    
    /// <summary>
    /// Tests if we are able to assign an employee to a specific event when they do not have conflicting events
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestMarkEventAsActive(){}
    
    /// <summary>
    /// Tests to make sure we can not assignee an event to an employee with a conflicting pre-existing event
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestMarkEventAsActive_Conflicting(){}
    
    /// <summary>
    /// Tests to make sure we can not assign an events assignee as a client
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestMarkEventAsActive_Client(){}
    
    /// <summary>
    /// Tests if we can change the assignee of an event to a different employee
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestChangeEventAsignee(){}
    
    /// <summary>
    /// Tests if we can remove an employee from a specific event
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestRemoveCurrentEmployee(){}
    
    /// <summary>
    /// Tests if we can view all the events that a specific employee is assigned to
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestViewEmployeeEvents(){}
    
    /// <summary>
    /// Tests if we can view all events that require a specific type of resource
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestViewResourceEvents(){}
    
    /// <summary>
    /// Tests if we can see all events that are held on a specific day (Month and weekday)
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestViewEventsAtTime(){}
    
    /// <summary>
    /// Tests if we can add an event while logged in as a client, should allow
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestAddEvent_Client(){}
    
    /// <summary>
    /// Tests to make sure we can not add an event if we are an employee
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestAddEvent_Employee(){}
    
    /// <summary>
    /// Tests if we can retrieve a specific event from its event id
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestGetSpecificEvent(){}
}