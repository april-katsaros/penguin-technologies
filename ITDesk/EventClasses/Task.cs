using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ITDesk.UserClasses;

namespace ITDesk.EventClasses;

/// <summary>
/// Author: Khymari Sandy
/// This class allows us to easily itterate over all different task types to easily see the cost of each one and choose the type of payment depending on the task type
/// Can most likely be an interface
/// </summary>

public abstract class Task
{
    [MaxLength(41)]
    public string Id {get; set;}
    public abstract string Name { get; }
    public abstract double Rate { get; }
    public double Hours { get; set; }

    [Required]
    public PaymentType PaymentType { get; set; }
    public Event Event { get; set; } = null!;
    
    public List<Employee> Employees { get; set; } = new();

    /// <summary>
    /// Assigns the payment type to a task
    /// </summary>
    public Task(PaymentType paymentType)
    {
        Id = $"Task_{Guid.NewGuid()}";
        PaymentType = paymentType;
    }
    
    public Task(){}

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