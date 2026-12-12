using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingService.Application.Common
{
    public static class BookingTelemetry
    {
        public static readonly ActivitySource ActivitySource = new("BookingService");
    }
}
