namespace EnYakin360.Domain.Enums;

public enum NotificationType
{
    Push = 0,
    SMS = 1,
    InApp = 2,
    Email = 3
}

public enum NotificationCategory
{
    Subscription = 0,
    Document = 1,
    Bid = 2,
    Listing = 3,
    Complaint = 4,
    System = 5,
    Dispatch = 6
}

public enum NotificationPriority
{
    Low = 0,
    Normal = 1,
    High = 2,
    Urgent = 3
}
