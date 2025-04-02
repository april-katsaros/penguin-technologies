namespace ITDesk.EventClasses;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to calculate the cost and handle tasks that are of the repair type
/// </summary>
public class RepairTask : Task
{
    public override string Name => "Repair Task";
    public override double Rate => 89.99;
    
    /// <summary>
    /// initializes the repair task and sets its payment type
    /// </summary>
    /// <param name="paymentType">The type of payment that should be associated with this task</param>
    public RepairTask() : base(PaymentType.Fixed) {}

    /// <summary>
    /// Calulcates the cost of a repair task, factoring in the payment type and type of task.
    /// However does not consider the locality of the task
    /// </summary>
    /// <returns>The total cost of the task</returns>
    public override double CalculateCost()
    {
        return Rate;
    }
}