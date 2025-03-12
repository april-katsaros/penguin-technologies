namespace ITDesk;

/// <summary>
/// Author: Khymari Sandy
/// Can most likely be an interface
/// </summary>
public abstract class Task
{
    public abstract string Name { get; }
    private readonly PaymentType _paymentType;
    public PaymentType PaymentType => _paymentType;
    
    /// <summary>
    /// Assigns the payment type to a task
    /// </summary>
    /// <param name="paymentType">The type of payment the client chose</param>
    public Task(){}

    /// <summary>
    /// Calculates the total cost of the task, factoring in the payment type and type of task.
    /// However does not consider the locality of the task.
    /// </summary>
    /// <returns>A double representing the cost the client would need to pay</returns>
    public abstract double CalculateCost();
}