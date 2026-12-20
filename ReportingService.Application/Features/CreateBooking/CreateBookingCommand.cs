using MediatR;
using ReportingService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportingService.Application.Features.CreateBooking
{
    public record CreateBookingCommand
    (
        int RoomId,
        string RoomName,
        DateOnly BookingDate,
        TimeOnly StartTime,
        TimeOnly EndTime,
        int NumberOfAttendees,
        decimal Total,
        string Status,
        string PaymentStatus,
        DateTime CreatedAt
    ) : IRequest<int>;
}
