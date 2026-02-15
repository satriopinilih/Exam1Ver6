namespace Exam1Ver6.Application.DTO
{
    public class BookTicketRequest
    {
        public List<BookTicketItem> Tickets { get; set; } = new();
    }

    public class BookTicketItem
    {
        public string? TicketCode { get; set; }
        public int TicketQuantity { get; set; }
    }
}
