using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Timis_Maria_Lab2.Models;

namespace Timis_Maria_Lab2.Data
{
    public class Timis_Maria_Lab2Context : DbContext
    {
        public Timis_Maria_Lab2Context (DbContextOptions<Timis_Maria_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Timis_Maria_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Timis_Maria_Lab2.Models.Publisher> Publisher { get; set; } = default!;

        public DbSet<Timis_Maria_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Timis_Maria_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Timis_Maria_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Timis_Maria_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;


    }
}
