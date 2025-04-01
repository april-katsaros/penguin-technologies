using ITDesk;

namespace ITDeskTest;

/// <summary>
/// Author: Khymari Sandy
/// This test class is used to test the functionalities of the repair task, and inevitably also tests ITask
/// </summary>
[TestClass]
public class RepairTaskTest
{
    /// <summary>
    /// Tests if the name is correctly overridden
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestName()
    {
        string desired = "Repair Task";
        ITDesk.Task t = new RepairTask();
        Assert.AreEqual(desired, t.Name);
    }

    /// <summary>
    /// Tests if the payment type is set correctly, should always be FIXED
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestPaymentType()
    {
        PaymentType p = PaymentType.Fixed;
        ITDesk.Task t = new RepairTask();
        Assert.AreEqual(p, t.PaymentType);
    }

    /// <summary>
    /// Tests if we can obtain the correct price of a repair task at a fixed rate
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestCalculateCost()
    {
        double cost = 89.99;
        ITDesk.Task t = new RepairTask();
        Assert.AreEqual(cost, t.CalculateCost());
    }
}