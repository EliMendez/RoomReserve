using BookingService.Application.Interfaces;
using BookingService.Application.Interfaces.ServiceClient;
using BookingService.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Application.Features.Bookings.UpdateBooking
{
    public class UpdateBookingHandle : IRequestHandler<UpdateBookingCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRoomServiceClient _roomService;
        private readonly IRoomRateServiceClient _roomRateService;

        public UpdateBookingHandle(
            IUnitOfWork unitOfWork, 
            IRoomServiceClient roomService,
            IRoomRateServiceClient roomRateService
        ) {
            _unitOfWork = unitOfWork;    
            _roomService = roomService;
            _roomRateService = roomRateService;
        }

        public async Task<bool> Handle(UpdateBookingCommand request, CancellationToken cancellationToken)
        {
            var booking = await _unitOfWork.Bookings.GetByIdAsync(request.BookingId);
            if (booking == null)
                throw new KeyNotFoundException("La reservación no existe");

            if (booking.Status != BookingStatus.PENDING.ToString())
                throw new InvalidOperationException("La reservación no se puede editar");

            var room = await _roomService.GetRoomByIdAsync(booking.RoomId);
            if (room == null)
                throw new KeyNotFoundException("La sala no existe");

            if (room.Status != "ACTIVE")
                throw new InvalidOperationException("La sala está inactiva");

            if (room.Capacity < request.NumberOfAttendees)
                throw new InvalidOperationException("La cantidad de asistentes no debe superar la capacidad de la sala");

            var hasOverlap = await _unitOfWork.Bookings.HasOverlapAsync(booking.RoomId, request.BookingDate, request.StartTime, request.EndTime, request.BookingId);
            if (hasOverlap)
                throw new InvalidOperationException("El horario seleccionado ya está ocupado para esta sala.");

            var rates = await _roomRateService.GetRoomRatesAsync(room.RoomId);
            decimal subtotal = 0;

            if (request.EndTime <= request.StartTime)
                throw new InvalidOperationException("La hora final debe ser mayor que la hora inicial");

            var totalDuration = request.EndTime - request.StartTime;
            var durationHours = (decimal)totalDuration.TotalHours;

            foreach (var rate in rates)
            {
                var startTime = request.StartTime > rate.StartTime ? request.StartTime : rate.StartTime;
                var endTime = request.EndTime > rate.EndTime ? request.EndTime : rate.EndTime;

                if (startTime < endTime)
                {
                    var duration = endTime - startTime;
                    subtotal += (decimal)duration.TotalHours * rate.PricePerHour * request.NumberOfAttendees;
                }
            }

            booking.BookingDate = request.BookingDate;
            booking.StartTime = request.StartTime;
            booking.EndTime = request.EndTime;
            booking.NumberOfAttendees = request.NumberOfAttendees;
            booking.Duration = durationHours;
            booking.Subtotal = subtotal;
            booking.Total = subtotal;

            _unitOfWork.Bookings.Update(booking);
            var result = await _unitOfWork.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
