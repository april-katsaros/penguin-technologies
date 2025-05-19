namespace ITDesk.EventClasses;

/// <summary>
/// Author: Khymari Sandy
/// A enum used to determine the status of an event
/// </summary>
public enum Status
{
    ToDo, // When an event is made but has no associated employee
    InProgress, // When an event has an assigned employee
    Completed, // When an event has been marked as completed by the assigned employee
    Overdue, // When the date for the event has passed and it is not completed
    Cancelled // When the client has chosen to cancel their request before it got completed
}