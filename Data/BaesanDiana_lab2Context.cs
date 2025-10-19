using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Baesan.Diana_lab2.Models;

namespace Baesan.Diana_lab2.Data
{
    public class BaesanDiana_lab2Context : DbContext
    {
        public BaesanDiana_lab2Context (DbContextOptions<BaesanDiana_lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Baesan.Diana_lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Baesan.Diana_lab2.Models.Author> Author { get; set; } = default!;
    }
}
