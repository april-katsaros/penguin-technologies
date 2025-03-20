namespace ITDesk;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to calculate the cost and handle tasks that are of the setup type
/// </summary>
public class SetupTask
{
    public override string Name => "Setup Task";
    
    /// <summary>
    /// Initializes the setup task and sets its payment type
    /// </summary>
    /// <param name="paymentType">The type of payment that should be associated with this task</param>
    public SetupTask(PaymentType paymentType){}
    
    /// <summary>
    /// Calulcates the cost of a setup task, factoring in the payment type and type of task.
    /// However does not consider the locality of the task
    /// </summary>
    /// <returns>The total cost of the task</returns>
    public override double CalculateCost(){}

}