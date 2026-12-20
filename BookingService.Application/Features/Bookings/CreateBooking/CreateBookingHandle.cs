using AutoMapper;
using BookingService.Application.Common;
using BookingService.Application.Features.Bookings.GetByIdBooking;
using BookingService.Application.Interfaces;
using BookingService.Application.Interfaces.Publisher;
using BookingService.Application.Interfaces.ServiceClient;
using BookingService.Domain.Entities;
using BookingService.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;
using RoomReserve.Contracts.Bookings;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Application.Features.Bookings.CreateBooking
{
    public class CreateBookingHandle : IRequestHandler<CreateBookingCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRoomServiceClient _roomServiceClient;
        private readonly IRoomRateServiceClient _roomRateServiceClient;
        private readonly IMessagePublisher _requestPublisher;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateBookingHandle> _logger;
        public CreateBookingHandle(
            IUnitOfWork unitOfWork,
            IRoomServiceClient roomServiceClient,
            IRoomRateServiceClient roomRateServiceClient,
            IMessagePublisher requestPublisher,
            IMapper mapper,
            ILogger<CreateBookingHandle> logger
        ) { 
            _unitOfWork = unitOfWork;
            _roomServiceClient = roomServiceClient;
            _roomRateServiceClient = roomRateServiceClient;
            _requestPublisher = requestPublisher;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<int> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
        {
            using var activity = BookingTelemetry.ActivitySource.StartActivity("Create Booking");

            activity?.SetTag("booking.room_id", request.RoomId);
            activity?.SetTag("booking.attendees", request.NumberOfAttendees);
            activity?.SetTag("booking.date", request.BookingDate.ToString());
            activity?.SetTag("booking.start_time", request.StartTime.ToString());
            activity?.SetTag("booking.end_time", request.EndTime.ToString());

            var room = await _roomServiceClient.GetRoomByIdAsync(request.RoomId);

            if (room is null)
            {
                _logger.LogWarning("No se encontro la sala {RoomId}.", request.RoomId);

                activity?.SetStatus(ActivityStatusCode.Error, "La sala no existe.");

                throw new KeyNotFoundException("La sala no existe.");
            }

            if (room.Status != "ACTIVE")
            {
                _logger.LogWarning("La sala {RoomId} no está activa.", request.RoomId);

                activity?.SetStatus(ActivityStatusCode.Error, "La sala está inactiva.");

                throw new InvalidOperationException("La sala está inactiva.");
            }
            
            if(request.NumberOfAttendees > room.Capacity)
            {
                _logger.LogWarning("La cantidad de asistentes {NumberOfAttendees} supera la capacidad de la sala {Capacity}.", request.NumberOfAttendees, room.Capacity);

                activity?.SetStatus(ActivityStatusCode.Error, "La cantidad de asistentes supera la capacidad.");

                throw new InvalidOperationException("La cantidad de asistentes no debe superar la capacidad de la sala.");
            }

            var hasOverlap = await _unitOfWork.Bookings.HasOverlapAsync(request.RoomId, request.BookingDate, request.StartTime, request.EndTime);
            if (hasOverlap)
            {
                _logger.LogWarning(
                    "El horario solicitado se superpone con otra reserva. RoomId: {RoomId}, Fecha: {BookingDate}, Inicio: {StartTime}, Fin: {EndTime}.", 
                    request.RoomId, request.BookingDate, request.StartTime, request.EndTime
                );

                activity?.SetStatus(ActivityStatusCode.Error, "El horario no está disponible.");

                throw new InvalidOperationException("El horario de la reserva esta superpuesto con otra para la sala.");
            }

            var rates = await _roomRateServiceClient.GetRoomRatesAsync(request.RoomId);

            decimal subtotal = 0;
            var totalDuration = request.EndTime - request.StartTime;
            var durationHours = (decimal)totalDuration.TotalHours;

            using (var calculationActivity = BookingTelemetry.ActivitySource.StartActivity("Calculate Booking Total"))
            {
                calculationActivity?.SetTag("booking.duration_hours", durationHours);
                calculationActivity?.SetTag("booking.attendees", request.NumberOfAttendees);

                foreach (var rate in rates)
                {
                    var startTime = request.StartTime > rate.StartTime
                        ? request.StartTime
                        : rate.StartTime;

                    var endTime = request.EndTime < rate.EndTime
                        ? request.EndTime
                        : rate.EndTime;

                    if (startTime < endTime)
                    {
                        var duration = endTime - startTime;
                        subtotal += (decimal)duration.TotalHours * rate.PricePerHour * request.NumberOfAttendees;
                    }
                }

                calculationActivity?.SetTag("booking.subtotal", subtotal);
            }

            var booking = _mapper.Map<Booking>(request);

            booking.Duration = durationHours;
            booking.Subtotal = subtotal;
            booking.Total = subtotal;
            booking.Status = BookingStatus.PENDING.ToString();

            using (var saveActivity = BookingTelemetry.ActivitySource.StartActivity("Save Booking"))
            {
                await _unitOfWork.Bookings.AddAsync(booking);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                saveActivity?.SetTag("booking.id", booking.BookingId);
                saveActivity?.SetTag("booking.total", booking.Total);
            }

            _logger.LogInformation("La reservación {BookingId} ha sido creada para la sala {RoomId}.",
                booking.BookingId,
                booking.RoomId);

            using (var publishActivity = BookingTelemetry.ActivitySource.StartActivity("Publish BookingCreatedEvent", ActivityKind.Producer))
            {
                publishActivity?.SetTag("booking.id", booking.BookingId);
                publishActivity?.SetTag("room.id", booking.RoomId);
                publishActivity?.SetTag("booking.total", booking.Total);

                var bookingCreatedEvent = new BookingCreatedEvent(
                    BookingId: booking.BookingId,
                    RoomId: booking.RoomId,
                    RoomName: room.Name,
                    BookingDate: booking.BookingDate,
                    StartTime: booking.StartTime,
                    EndTime: booking.EndTime,
                    NumberOfAttendees: booking.NumberOfAttendees,
                    Total: booking.Total,
                    Email: request.Email,
                    Status: booking.Status,
                    PaymentStatus: booking.PaymentStatus,
                    CreatedAt: DateTime.Now
                );

                await _requestPublisher.PublishAsync(bookingCreatedEvent);
            }

            _logger.LogInformation(
                "BookingCreatedEvent publicado para la reservación {BookingId}.",
                booking.BookingId);

            return booking.BookingId;
        }
    }
}