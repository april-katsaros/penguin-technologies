namespace ITDesk.EventClasses;

/// <summary>
/// Author: Khymari Sandy
/// This class is used to calculate the cost and handle tasks that are of the setup type
/// </summary>
public class SetupTask : Task
{
    public override string Name => "Setup Task";
    public override double Rate => 50.0;
    public double Hours { get; set; }

    /// <summary>
    /// Initializes the setup task and sets its payment type
    /// </summary>
    /// <param name="paymentType">The type of payment that should be associated with this task</param>
    public SetupTask() : base(PaymentType.Hourly) {}

    /// <summary>
    /// Calulcates the cost of a setup task, factoring in the payment type and type of task.
    /// However does not consider the locality of the task
    /// </summary>
    /// <returns>The total cost of the task</returns>
    public override double CalculateCost()
    {
        return Hours * Rate;
    }

}