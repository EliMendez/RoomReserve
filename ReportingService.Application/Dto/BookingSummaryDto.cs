using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportingService.Application.Dto
{
    public record BookingSummaryDto
    (
        int pendingReservations,
        int confirmedReservations,
        int canceledReservations,
        int completedReservations
    );
}
