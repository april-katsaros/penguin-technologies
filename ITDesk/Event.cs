namespace ITDesk;

/// <summary>
/// Author: Khymari Sandy
/// This is the class that is in charge of handling all the information related to a specific event
/// </summary>
public class Event
{
    private readonly string _id;
    public string Id => _id;
    public bool IsLocal { get; private set; }
    private readonly Task _task;
    public Task Task => _task;
    public User? Employee { get; set; }
    private readonly User _client;
    public User Client => _client;
    public List<IResource> Resources { get; set; }
    public string Description { get; private set; }

    /// <summary>
    /// Creates a new Event for the currently logged-in user with all their specifications
    /// </summary>
    /// <param name="client">The client that is currently logged-in</param>
    /// <param name="isLocal">Whether the client chose to come to our office or have us go to them</param>
    /// <param name="task">The task that shall be associated with this event</param>
    /// <param name="description">The clients description on the issue at hand</param>
    public Event(User client, bool isLocal, Task task, string description){}
    
    /// <summary>
    /// Generates a easily readable string for the user representing this Event
    /// </summary>
    /// <returns>A neatly formated string</returns>
    public override string ToString(){}
}