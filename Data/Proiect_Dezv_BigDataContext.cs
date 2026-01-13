using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Proiect_Dezv_BigData.Models;

namespace Proiect_Dezv_BigData.Data
{
    public class Proiect_Dezv_BigDataContext : DbContext
    {
        public Proiect_Dezv_BigDataContext (DbContextOptions<Proiect_Dezv_BigDataContext> options)
            : base(options)
        {
        }

        public DbSet<Proiect_Dezv_BigData.Models.Category> Category { get; set; } = default!;
        public DbSet<Proiect_Dezv_BigData.Models.Comment> Comment { get; set; } = default!;
        public DbSet<Proiect_Dezv_BigData.Models.Department> Department { get; set; } = default!;
        public DbSet<Proiect_Dezv_BigData.Models.Employee> Employee { get; set; } = default!;
        public DbSet<Proiect_Dezv_BigData.Models.Ticket> Ticket { get; set; } = default!;
    }
}
