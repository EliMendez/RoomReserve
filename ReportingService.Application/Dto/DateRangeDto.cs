using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportingService.Application.Dto
{
    public record DateRangeDto
    (
        DateOnly startDate,
        DateOnly endDate
    );
}
