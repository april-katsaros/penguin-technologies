namespace ITDeskTest;

/// <summary>
/// Author: Tin Tran
/// Class used to test the functionality of the Tool Kit resource class
/// </summary>
[TestClass]
public class ToolKitResourceTest {
    /// <summary>
    /// Tests if the CheckAvailability method returns true given a time that is available in the worktimes list 
    /// </summary>
    [TestMethod]
    public void TestCheckAvailability_ValidTime(){}
    
    /// <summary>
    /// Tests if the CheckAvailability method returns false given a time that is unavailable in the worktimes list
    /// </summary>
    [TestMethod]
    public void TestCheckAvailability_InvalidTime(){}
}