namespace RoomReserve.Contracts.Bookings
{
    public record BookingCreatedEvent(
        int BookingId,
        int RoomId,
        string RoomName,
        DateOnly BookingDate,
        TimeOnly StartTime,
        TimeOnly EndTime,
        int NumberOfAttendees,
        decimal Total,
        string Email,
        string Status,
        string PaymentStatus,
        DateTime CreatedAt
    );
}