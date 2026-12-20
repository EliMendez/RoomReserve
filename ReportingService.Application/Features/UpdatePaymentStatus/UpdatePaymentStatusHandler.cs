using MediatR;
using ReportingService.Application.Interfaces.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportingService.Application.Features.UpdatePaymentStatus
{
    public class UpdatePaymentStatusHandler : IRequestHandler<UpdatePaymentStatusCommand>
    {
        private readonly IBookingRepository _bookingRepository;
        public UpdatePaymentStatusHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task Handle(UpdatePaymentStatusCommand request, CancellationToken cancellationToken)
        {
            var booking = await _bookingRepository.GetByIdAsync(request.BookingId);

            if (booking == null)
                throw new KeyNotFoundException("La reservación de la sala no existe.");

            booking.PaymentStatus = request.PaymentStatus;

            await _bookingRepository.UpdateAsync(booking);
        }
    }
}
