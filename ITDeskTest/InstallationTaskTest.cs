using ITDesk;
using ITDesk.EventClasses;

namespace ITDeskTest;

/// <summary>
/// Author: Khymari Sandy
/// This test class is used to test the functionalities of the installation task, and inevitably also tests ITask
/// </summary>
[TestClass]
public class InstallationTaskTest
{
    /// <summary>
    /// Tests if the name is correctly overidden
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestName()
    {
        string desired = "Installation Task";
        ITDesk.EventClasses.Task t = new InstallationTask();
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
        ITDesk.EventClasses.Task t = new InstallationTask();
        Assert.AreEqual(p, t.PaymentType);
    }

    /// <summary>
    /// Tests if we can obtain the correct price of a installation task at a fixed rate
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public void TestCalculateCost()
    {
        double cost = 39.99;
        ITDesk.EventClasses.Task t = new InstallationTask();
        Assert.AreEqual(cost, t.CalculateCost());
    }
}