using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace Proiect_Dezv_BigData.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Open"; // Open, Closed

        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public ICollection<Comment>? Comments { get; set; }
    }
}

