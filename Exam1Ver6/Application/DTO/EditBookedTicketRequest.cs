namespace Exam1Ver6.Application.DTO
{
    public class EditBookedTicketRequest
    {
        public List<EditTicketItem> Tickets { get; set; } = new();
    }

    public class EditTicketItem
    {
        public string? TicketCode { get; set; }
        public int LatestQuantity { get; set; }
    }
}
