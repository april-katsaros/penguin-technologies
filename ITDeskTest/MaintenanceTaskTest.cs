using ITDesk.EventClasses;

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
    public void TestRequest()
    {
        string desired = "DeepClean";
        MaintenanceTask t = new MaintenanceTask(MaintainType.DeepClean);
        Assert.AreEqual(desired, t.MaintainType.ToString());
    }

    /// <summary>
    /// Tests if the name is correctly overriden
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestName()
    {
        string desired = "Maintenance Task";
        ITDesk.EventClasses.Task t = new MaintenanceTask(MaintainType.DeepClean);
        Assert.AreEqual(desired, t.Name);
    }

    /// <summary>
    /// Tests if the payment type is correct, should always be HOURLY
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestPaymentType()
    {
        PaymentType desired = PaymentType.Hourly;
        ITDesk.EventClasses.Task t = new MaintenanceTask(MaintainType.DeepClean);
        Assert.AreEqual(desired, t.PaymentType);
    }

    /// <summary>
    /// Tests if we can obtain the correct price of maintenance task at a hourly rate
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestCalculateCost()
    {
        double desired = 65.99;
        MaintenanceTask t = new MaintenanceTask(MaintainType.DeepClean);
        t.Hours = 2;
        Assert.AreEqual(desired, t.CalculateCost());
    }
}