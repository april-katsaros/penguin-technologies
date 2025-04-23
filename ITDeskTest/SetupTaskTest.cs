using ITDesk;
using ITDesk.EventClasses;

namespace ITDeskTest;

/// <summary>
/// Author: Khymari Sandy
/// This test class is used to test the functionalities of the setup task, and inevitably also tests ITask
/// </summary>
[TestClass]
public class SetupTaskTest
{
    /// <summary>
    /// Tests if the name is correctly overridden
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestName()
    {
        string desired = "Setup Task";
        ITDesk.EventClasses.Task t = new SetupTask();
        Assert.AreEqual(desired, t.Name);
    }

    /// <summary>
    /// Tests if the payment type is set correctly, should always be HOURLY
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestPaymentMethod()
    {
        PaymentType desired = PaymentType.Hourly;
        ITDesk.EventClasses.Task t = new SetupTask();
        Assert.AreEqual(desired, t.PaymentType);
    }

    /// <summary>
    /// Tests if we can obtain the correct price of a setup task at a hourly rate
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestCalculateCost()
    {
        double desired = 100;
        SetupTask t = new SetupTask();
        t.Hours = 2;
        Assert.AreEqual(desired, t.CalculateCost());
    }
}