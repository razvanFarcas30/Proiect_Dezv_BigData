using System.Net.Sockets;

namespace Proiect_Dezv_BigData.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public ICollection<Ticket>? Tickets { get; set; }
    }
}
