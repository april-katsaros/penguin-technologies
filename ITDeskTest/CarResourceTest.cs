namespace ITDeskTest;
using ITDesk;

/// <summary>
/// Author: Tin Tran
/// Class used to test the functionality of the car resource class
/// </summary>
[TestClass]
public class CarResourceTest {

    /// <summary>
    /// Tests if an empty Id in the constructor returns an argument exception
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "The Id of a resource cannot be an empty string")]
    public void TestConstructor_EmptyId() {
        CarResource testResource = new CarResource("", "TestCarResource", 50.0, 5);
    }

    /// <summary>
    /// Tests if an empty name in the constructor returns an argument exception
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "The name of a resource cannot be an empty string")]
    public void TestConstructor_EmptyName() {
        CarResource testResource = new CarResource("1", "", 50.0, 5);
    }

    /// <summary>
    /// Tests the copy constructor of the resource
    /// </summary>
    [TestMethod]
    public void TestCopyConstructor() {
        CarResource testResource = new CarResource("1", "TestCarResource", 50.0, 5);
        CarResource copyResource = new CarResource(testResource);
        Assert.AreEqual(testResource.Id, copyResource.Id, "The Id of the copied resource should be the same as the original resource.");
        Assert.AreEqual(testResource.Name, copyResource.Name, "The name of the copied resource should be the same as the original resource.");
        // Work times will not be the same as they are deep copied
        Assert.AreEqual(testResource.WorkTimes.Count, copyResource.WorkTimes.Count, "The amount of work times of the copied resource should be the same as the original resource.");
        Assert.AreEqual(testResource.AvailableGas, copyResource.AvailableGas, "The available gas of the copied resource should be the same as the original resource.");
        Assert.AreEqual(testResource.GasConsumption, copyResource.GasConsumption, "The gas consumption of the copied resource should be the same as the original resource.");
    }

    /// <summary>
    /// Tests if an available gas amount less than 0 in the constructor returns an argument exception
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "The available gas of a resource cannot be less than zero")]
    public void TestConstructor_AvailableGasLessThanZero() {
        CarResource testResource = new CarResource("1", "TestCarResource", -1, 5);
    }

    /// <summary>
    /// Tests if a gas consumption amount of less that 0 in the constructor returns an argument exception
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "The gas consumption of a resource cannot be less than zero")]
    public void TestConstructor_GasConsumptionLessThanZero() {
        CarResource testResource = new CarResource("1", "TestCarResource", 1, -5);
    }

    /// <summary>
    /// Tests the constructor of the resource
    /// </summary>
    [TestMethod]
    public void TestConstructor() {
        CarResource testResource = new CarResource("1", "TestCarResource", 50.5, 5);
    }

    /// <summary>
    /// Tests if the CheckAvailability method returns true given a time that is not in the worktimes list 
    /// </summary>
    [TestMethod]
    public void TestCheckAvailability_ValidTime() {
        CarResource testResource = new CarResource("1", "TestCarResource", 50.0, 5);
        DateTime startTime = new DateTime(2024, 1, 1);
        DateTime endTime = new DateTime(2025, 1, 1);
        WorkTime testWorkTime = new WorkTime(startTime, endTime);
        Assert.IsTrue(testResource.CheckAvailability(testWorkTime), "A work time should be available if there is no conflicting work time in the work times list.");
    }
    
    /// <summary>
    /// Tests if the CheckAvailability method returns false given a time that is conflicting in the worktimes list
    /// </summary>
    [TestMethod]
    public void TestCheckAvailability_InvalidTime() {
        List<WorkTime> workTimes = new List<WorkTime>();
        workTimes.Add(new WorkTime(new DateTime(2024, 1, 1), new DateTime(2025, 1, 1)));
        CarResource testResource = new CarResource("1", "TestCarResource", workTimes, 50.0, 5);
        // Create a work time that is in between the example work time
        WorkTime conflictingWorkTime = new WorkTime(new DateTime(2024, 6, 1), new DateTime(2024, 9, 1));
        Assert.IsFalse(testResource.CheckAvailability(conflictingWorkTime), "The CheckAvailability method should return false"
        + "if the work time given is conflicting with another work time already in the work times list");
    }

    /// <summary>
    /// Tests the to string method for the desirable result
    /// </summary>
    [TestMethod]
    public void TestToString() {
        List<WorkTime> workTimes = new List<WorkTime>();
        workTimes.Add(new WorkTime(new DateTime(2024, 1, 1), new DateTime(2025, 1, 1)));
        CarResource testResource = new CarResource("1", "TestCarResource", workTimes, 50.0, 5);
        string expected =   "Id = 1\n"
                            + "Name = TestCarResource\n"
                            + "Time Slots being used = 1/1/2024 12:00:00 AM - 1/1/2025 12:00:00 AM\n"
                            + "Available Gas = 50\n"
                            + "Gas Consumption = 5";
        Assert.AreEqual(expected, testResource.ToString(), "The ToString method should return the proper string representation in the correct format");
    }

    /// <summary>
    /// Tests to see if setting the available gas property below zero would throw an argument exception
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "The available gas of a car resource cannot be set to a value less than zero.")]
    public void TestSetAvailableGas_LessThanZero() {
        CarResource testResource = new CarResource("1", "TestCarResource", 50.0, 5);
        testResource.AvailableGas = -1;
    }

    /// <summary>
    /// Tests to see if setting the gas consumption property below zero would throw an argument exception
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentException),
    "The gas consumption of a resource cannot be set to a value less than zero.")]
    public void TestSetGasConsumption_LessThanZero() {
        CarResource testResource = new CarResource("1", "TestCarResource", 50.0, 5);
        testResource.AvailableGas = -1;
    }

    /// <summary>
    /// Tests if the gas cost returned from the GetGasCost is correct
    /// </summary>
    [TestMethod]
    public void TestGetGasCost() {
        // Call the method that only performs the API call and returns its results
        var callApiReturnTask = CarResource.CallApi();
        double? actual = CarResource.GetGasCost();
        Dictionary<string, Dictionary<string, string>> dictOfResults = callApiReturnTask.Result;
        string priceString = dictOfResults["0"]["price"];
        double expected = Convert.ToDouble(priceString.Substring(0, priceString.Length-1));
        Assert.AreEqual(expected, actual, "The cost of gas should be the same for both the CallApi method and the GetCasCost method.");
    }

}