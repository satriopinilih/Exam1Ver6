using Exam1Ver6.Application.Command;
using Exam1Ver6.Application.DTO;
using Exam1Ver6.Application.Querry;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace Exam1Ver6.Application.Controller
{


    [ApiController]
    [Route("api/v1")]
    public class TicketsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TicketsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get-available-ticket")]
        [ProducesResponseType(typeof(IEnumerable<GetAvailableTicketDTO>), 200)]
        [ProducesResponseType(400)]  
        public async Task<IActionResult> GetAvailableTickets([FromQuery] GetAvailableTicketsQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("book-ticket")]
        [ProducesResponseType(typeof(BookTicketResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> BookTicket([FromBody] BookTicketRequest request)
        {
            var command = new BookTicketCommand { Request = request };
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("get-booked-ticket/{bookedTicketId:int}")]
        [ProducesResponseType(typeof(GetBookedTicketResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetBookedTicket(int bookedTicketId)
        {
            var querry = new GetBookedTicketQuery { BookedTicketId = bookedTicketId };
            var result = await _mediator.Send(querry);
            return Ok(result);
        }

        [HttpDelete("revoke-ticket/{bookedTicketId:int}/{ticketCode}/{qty:int}")]
        [ProducesResponseType(typeof(RevokeTicketResponse), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> RevokeTicket(int bookedTicketId, string ticketCode, int qty)
        {
            var command = new RevokeTicketCommand { BookedTicketId = bookedTicketId, TicketCode = ticketCode, Qty = qty };
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("edit-booked-ticket/{bookedTicketId:int}")]
        [ProducesResponseType(typeof(EditBookedTicketResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> EditBookedTicket(int bookedTicketId, [FromBody] EditBookedTicketRequest request)
        {
            var command = new EditBookedTicketCommand { BookedTicketId = bookedTicketId, Request = request };
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
