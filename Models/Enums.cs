namespace CemeteryManagementAPI.Models;

public enum UserRole
{
    Admin = 1,
    Personnel = 2,
    Citizen = 3
}

public enum PlotType
{
    Single = 1,
    Family = 2,
    MultiCapacity = 3  // Maps to 'Multi-Capacity' in database
}

public enum PlotStatus
{
    Available = 1,
    Occupied = 2,
    Sold = 3,
    Reserved = 4
}

public enum ServiceType
{
    Cleaning = 1,
    Planting = 2,
    Repair = 3
}

public enum TaskStatus
{
    Pending = 1,
    Started = 2,
    Completed = 3,
    Cancelled = 4
}

