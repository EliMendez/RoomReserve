using MediatR;
using ReportingService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportingService.Application.Features.UpdatePaymentStatus
{
    public record UpdatePaymentStatusCommand
    (
        int BookingId,
        string PaymentStatus
    ) : IRequest;
}
