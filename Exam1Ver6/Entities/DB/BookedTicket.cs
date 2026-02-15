using System.ComponentModel.DataAnnotations;
using Exam1Ver6.Entities.Data;

namespace Exam1Ver6.Entities.DB
{
    public class BookedTicket
    {
        public int Id { get; set; }
        [Required]
        public int TicketId { get; set; }
        public Ticket? Ticket { get; set; }  
        [Required]
        public int Quantity { get; set; }
        public DateTime BookingDate { get; set; } = DateTime.UtcNow;  
    }
}
