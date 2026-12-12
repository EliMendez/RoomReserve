using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Application.Dto.Bookings
{
    public record BookingDto
    (
        int BookingId,
        int RoomId,
        string RoomName,
        DateOnly BookingDate,
        TimeOnly StartTime,
        TimeOnly EndTime,
        int NumberOfAttendees,
        decimal Total,
        string Status,
        string PaymentStatus
    );
}
