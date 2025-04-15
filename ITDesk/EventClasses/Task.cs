using System.ComponentModel.DataAnnotations.Schema;

namespace ITDesk.EventClasses;

/// <summary>
/// Author: Khymari Sandy
/// This class allows us to easily itterate over all different task types to easily see the cost of each one and choose the type of payment depending on the task type
/// Can most likely be an interface
/// </summary>

public abstract class Task
{
    public string Id {get; set;}
    public abstract string Name { get; }
    private readonly PaymentType _paymentType;
    public abstract double Rate { get; }
    
    [NotMapped]
    public PaymentType PaymentType => _paymentType;

    /// <summary>
    /// Assigns the payment type to a task
    /// </summary>
    public Task(PaymentType paymentType)
    {
        _paymentType = paymentType;
    }

    /// <summary>
    /// Calculates the total cost of the task, factoring in the payment type and type of task.
    /// However does not consider the locality of the task.
    /// </summary>
    /// <returns>A double representing the cost the client would need to pay</returns>
    public abstract double CalculateCost();

    public override string ToString()
    {
        return $"Task type is: {Name}";
    }
}