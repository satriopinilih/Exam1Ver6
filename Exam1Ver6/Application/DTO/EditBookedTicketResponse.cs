namespace Exam1Ver6.Application.DTO
{
    public class EditBookedTicketResponse
    {
        public List<EditedTicketDetail> EditedTickets { get; set; } = new();
    }

    public class EditedTicketDetail
    {
        public string? TicketCode { get; set; }
        public string? TicketName { get; set; }
        public string? CategoryName { get; set; }
        public int RemainingQuantity { get; set; }
    }
}
