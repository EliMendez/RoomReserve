using MediatR;
using ReportingService.Application.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportingService.Application.Features.BookingSummary
{
    public record BookingSummaryQuery
    (
        DateOnly StartDate,
        DateOnly EndDate
    ) : IRequest<BookingSummaryDto?>;
}
