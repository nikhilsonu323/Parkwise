namespace Parkwise.Api.Domain.Enums;

public enum ParkingSessionStatus
{
    Active = 1,
    Completed = 2,
    Cancelled = 3
}

public enum PaymentMethod
{
    Cash = 1,
    Upi = 2
}

public enum PaymentStatus
{
    Completed = 1,
    Failed = 2
}

public enum RoundingMode
{
    Ceiling = 1,
    Floor = 2,
    Nearest = 3,
    Exact = 4
}

public enum ResetTokenChannel
{
    TempPassword = 1,
    EmailOtp = 2
}
