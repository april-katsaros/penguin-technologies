namespace ITDesk;

/// <summary>
/// Author: Tin Tran
/// Class used to test the functionality of the car resource class
/// </summary>
[TestClass]
public class CarResourceTest {
    /// <summary>
    /// Tests if the CheckAvailability method returns true given a time that is available in the worktimes list 
    /// </summary>
    [TestMethod]
    public void TestCheckAvailability(){}
    
    /// <summary>
    /// Tests if the CheckAvailability method returns false given a time that is unavailable in the worktimes list
    /// </summary>
    [TestMethod]
    public void TestCheckAvailabilityInvalidTime(){}

    /// <summary>
    /// Tests if the gas cost returned from the CalculateGasCost is correct
    /// </summary>
    [TestMethod]
    public void TestCalculateGasCost(){}
}