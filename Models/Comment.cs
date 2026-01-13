using System.ComponentModel.DataAnnotations;

namespace Proiect_Dezv_BigData.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime PostedDate { get; set; } = DateTime.Now;
        public int TicketId { get; set; }
        public Ticket? Ticket { get; set; }
        public string AuthorName { get; set; } = string.Empty;
    }
}
