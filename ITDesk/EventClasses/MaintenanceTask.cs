using System.ComponentModel.DataAnnotations.Schema;

namespace ITDesk.EventClasses;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to calculate the cost and handle tasks that are of the maintenance type
/// </summary>
public class MaintenanceTask : Task
{
    public override string Name => "Maintenance Task";
    public override double Rate => 20.0;
    private readonly MaintainType _maintainType;
    [NotMapped]
    public MaintainType MaintainType => _maintainType;
    public double Hours { get; set; }

    /// <summary>
    /// initializes the maintenance task, by setting up the payment type and the type of maintenance
    /// </summary>
    /// <param name="paymentType">The type of payment that should be associated with this task</param>
    /// <param name="maintainType">The type of maintainance the client is requesting</param>
    public MaintenanceTask(MaintainType maintainType) : base(PaymentType.Hourly)
    {
        _maintainType = maintainType;
    }

    /// <summary>
    /// Calulcates the cost of a maintenance task, factoring in the payment type and type of task.
    /// However does not consider the locality of the task
    /// </summary>
    /// <returns>The total cost of the task</returns>
    public override double CalculateCost()
    {
        return (Hours * Rate) + _maintainType.Cost();
    }
}