using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReportingService.Application.Dto;
using ReportingService.Application.Features.BookingSummary;

namespace ReportingService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportingController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ReportingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<BookingSummaryDto>> BookingSummary([FromQuery] DateRangeDto dto)
        {
            var query = new BookingSummaryQuery(
                StartDate: dto.startDate,
                EndDate: dto.endDate
            );

            var result = await _mediator.Send(query);

            return Ok(result);
        }
    }
}
