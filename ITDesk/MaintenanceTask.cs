namespace ITDesk;

public class MaintenanceTask : Task
{
    public override string Name => "Maintenance Task";
    
    /// <summary>
    /// initializes the maintenance task and sets its payment type
    /// </summary>
    /// <param name="paymentType">The type of payment that should be associated with this task</param>
    public MaintenanceTask(PaymentType paymentType){}
    
    /// <summary>
    /// Calulcates the cost of a maintenance task, factoring in the payment type and type of task.
    /// However does not consider the locality of the task
    /// </summary>
    /// <returns>The total cost of the task</returns>
    public override double CalculateCost(){}
}