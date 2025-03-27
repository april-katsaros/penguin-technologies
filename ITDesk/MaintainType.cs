namespace ITDesk;
/// <summary>
/// Author: April Katsaros
/// This enum holds types of maintenance
/// </summary>
public enum MaintainType {
    ApplyThermalPaste,
    DeepClean
}

/// <summary>
/// Author: Khymari Sandy
/// Methods needed for maintain type enum
/// </summary>
public static class MaintainTypeExtensions
{
    /// <summary>
    /// Retrieves the cost dependent on the maintain type
    /// </summary>
    /// <param name="maintainType">The current maintain type</param>
    /// <returns>Corresponding cost</returns>
    public static double Cost(this MaintainType maintainType)
    {
        return maintainType switch
        {
            MaintainType.ApplyThermalPaste => 5.99,
            MaintainType.DeepClean => 25.99,
        };
    }
}