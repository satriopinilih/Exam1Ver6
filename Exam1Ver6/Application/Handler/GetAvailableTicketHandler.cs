using System.Linq.Dynamic.Core;
using Exam1Ver6.Application.DTO;
using Exam1Ver6.Application.Querry;
using Exam1Ver6.Entities.DB;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Exam1Ver6.Application.Handler
{


    public class GetAvailableTicketHandler : IRequestHandler<GetAvailableTicketsQuery, IEnumerable<GetAvailableTicketDTO>>
    {
        private readonly TicketDbContext _context;

        public GetAvailableTicketHandler(TicketDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GetAvailableTicketDTO>> Handle(GetAvailableTicketsQuery request, CancellationToken cancellationToken)
        {
            
            var query = _context.Tickets
                .Include(t => t.Category)
                .Where(t => t.TotalQuota - t.SoldQuota > 0)  
                .AsQueryable();

            
            if (!string.IsNullOrEmpty(request.CategoryName))
                query = query.Where(t => t.Category.Name.Contains(request.CategoryName));
            if (!string.IsNullOrEmpty(request.TicketCode))
                query = query.Where(t => t.Code.Contains(request.TicketCode));
            if (!string.IsNullOrEmpty(request.TicketName))
                query = query.Where(t => t.Name.Contains(request.TicketName));
            if (request.Price.HasValue)
                query = query.Where(t => t.Price <= request.Price.Value);
            if (request.MinEventDate.HasValue)
                query = query.Where(t => t.EventDate >= request.MinEventDate.Value);
            if (request.MaxEventDate.HasValue)
                query = query.Where(t => t.EventDate <= request.MaxEventDate.Value);

           
            var orderBy = string.IsNullOrEmpty(request.OrderBy) ? "Code" : request.OrderBy;
            var orderState = string.IsNullOrEmpty(request.OrderState) ? "asc" : request.OrderState.ToLower();
            query = query.OrderBy($"{orderBy} {orderState}")
                         .ThenByDescending(t => t.EventDate)  
                         .ThenBy(t => t.Price);  

            // Project to DTO
            var results = await query
                .Select(t => new GetAvailableTicketDTO
                {
                    CategoryName = t.Category != null ? t.Category.Name : null,
                    TicketCode = t.Code,
                    TicketName = t.Name,
                    EventDate = t.EventDate,
                    Price = t.Price,
                    RemainingQuota = t.TotalQuota - t.SoldQuota 
                })
                .ToListAsync(cancellationToken);

            return results;
        }
    }
}
