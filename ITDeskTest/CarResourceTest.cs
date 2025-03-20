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
    public void Check_Availability_With_Valid_Time(){}
    
    /// <summary>
    /// Tests if the CheckAvailability method returns false given a time that is unavailable in the worktimes list
    /// </summary>
    [TestMethod]
    public void Check_Availability_With_Invalid_Time(){}

    /// <summary>
    /// Tests if the gas cost returned from the CalculateGasCost is correct
    /// </summary>
    [TestMethod]
    public void Gas_Cost_Correctly_Calculated(){}
}