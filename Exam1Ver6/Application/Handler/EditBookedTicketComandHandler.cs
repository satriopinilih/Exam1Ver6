using System.Net;
using Exam1Ver6.Application.Command;
using Exam1Ver6.Application.DTO;
using Exam1Ver6.Entities.DB;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace Exam1Ver6.Application.Handler
{


    public class EditBookedTicketCommandHandler : IRequestHandler<EditBookedTicketCommand, EditBookedTicketResponse>
    {
        private readonly TicketDbContext _context;

        public EditBookedTicketCommandHandler(TicketDbContext context)
        {
            _context = context;
        }

        public async Task<EditBookedTicketResponse> Handle(EditBookedTicketCommand request, CancellationToken cancellationToken)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var editedTickets = new List<EditedTicketDetail>();

                foreach (var item in request.Request.Tickets)
                {
                     
                    var bookedTicket = await _context.BookedTickets
                        .Include(bt => bt.Ticket)
                            .ThenInclude(t => t.Category)
                        .FirstOrDefaultAsync(bt => bt.Id == request.BookedTicketId && bt.Ticket.Code == item.TicketCode, cancellationToken);

                    if (bookedTicket == null)
                        throw new CustomProblemDetailsException("Validation Error", $"TicketCode '{item.TicketCode}' is not registered in the BookedTicket table for BookedTicketId '{request.BookedTicketId}'.", (int)HttpStatusCode.BadRequest);

                     
                    var remainingQuota = bookedTicket.Ticket.TotalQuota - bookedTicket.Ticket.SoldQuota;
                    if (item.LatestQuantity > remainingQuota)
                        throw new CustomProblemDetailsException("Validation Error", $"LatestQuantity '{item.LatestQuantity}' exceeds remaining quota '{remainingQuota}' for TicketCode '{item.TicketCode}'.", (int)HttpStatusCode.BadRequest);

                     
                    bookedTicket.Quantity = item.LatestQuantity;
                    _context.BookedTickets.Update(bookedTicket);

                    editedTickets.Add(new EditedTicketDetail
                    {
                        TicketCode = bookedTicket.Ticket?.Code,
                        TicketName = bookedTicket.Ticket?.Name,
                        CategoryName = bookedTicket.Ticket?.Category?.Name,
                        RemainingQuantity = bookedTicket.Quantity
                    });
                }

                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return new EditBookedTicketResponse { EditedTickets = editedTickets };
            }
            catch (CustomProblemDetailsException)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }

    public class CustomProblemDetailsException : Exception
    {
        public string Title { get; }
        public string Detail { get; }
        public int Status { get; }

        public CustomProblemDetailsException(string title, string detail, int status)
        {
            Title = title;
            Detail = detail;
            Status = status;
        }
    }
}
