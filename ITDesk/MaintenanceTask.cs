namespace ITDesk;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to calculate the cost and handle tasks that are of the maintenance type
/// </summary>
public class MaintenanceTask : Task
{
    public override string Name => "Maintenance Task";
    private readonly MaintainType _maintainType;
    public MaintainType MaintainType => _maintainType;
    
    /// <summary>
    /// initializes the maintenance task, by setting up the payment type and the type of maintenance
    /// </summary>
    /// <param name="paymentType">The type of payment that should be associated with this task</param>
    /// <param name="maintainType">The type of maintainance the client is requesting</param>
    public MaintenanceTask(PaymentType paymentType, MaintainType maintainType){}
    
    /// <summary>
    /// Calulcates the cost of a maintenance task, factoring in the payment type and type of task.
    /// However does not consider the locality of the task
    /// </summary>
    /// <returns>The total cost of the task</returns>
    public override double CalculateCost(){}
}