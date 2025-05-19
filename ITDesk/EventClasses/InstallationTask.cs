namespace ITDesk.EventClasses;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to calculate the cost and handle tasks that are of the installation type
/// </summary>
public class InstallationTask : Task
{
    public override string Name => "Installation Task";
    public override double Rate => 39.99;
    
    /// <summary>
    /// Initializes the installation task and sets its payment type
    /// </summary>
    /// <param name="paymentType">The type of payment that should be associated with this task</param>
    public InstallationTask() : base(PaymentType.Fixed) {}

    /// <summary>
    /// Calulcates the cost of a installation task, factoring in the payment type and type of task.
    /// However does not consider the locality of the task
    /// </summary>
    /// <returns>The total cost of the task</returns>
    public override double CalculateCost()
    {
        return Rate;
    }
}