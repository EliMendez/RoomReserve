using MediatR;
using ReportingService.Application.Dto;
using ReportingService.Application.Interfaces.Repository;
using ReportingService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportingService.Application.Features.BookingSummary
{
    public class BookingSummaryHandler : IRequestHandler<BookingSummaryQuery, BookingSummaryDto?>
    {
        private readonly IBookingRepository _bookingRepository;
        public BookingSummaryHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<BookingSummaryDto?> Handle(BookingSummaryQuery request, CancellationToken cancellationToken)
        {
            var bookings = await _bookingRepository.GetAllAsync(request.StartDate, request.EndDate);

            return new BookingSummaryDto(
                pendingReservations: bookings.Select(x => x.Status == BookingStatus.PENDING.ToString()).Count(),
                confirmedReservations: bookings.Select(x => x.Status == BookingStatus.CONFIRMED.ToString()).Count(),
                canceledReservations: bookings.Select(x => x.Status == BookingStatus.CANCELLED.ToString()).Count(),
                completedReservations: bookings.Select(x => x.Status == BookingStatus.COMPLETED.ToString()).Count()
            );
        }
    }
}
