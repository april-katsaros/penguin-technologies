namespace ITDesk;

public class InstallationTask : Task
{
    public override string Name => "Installation Task";
    
    public InstallationTask(PaymentType paymentType){}
    
    /// <summary>
    /// Calulcates the cost of a installation task, factoring in the payment type and type of task.
    /// However does not consider the locality of the task
    /// </summary>
    /// <returns></returns>
    public override double CalculateCost(){}
}