using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Enterty_Core___Buoi_7.Models;

namespace Enterty_Core___Buoi_7.Data
{
    public class Enterty_Core___Buoi_7Context : DbContext
    {
        public Enterty_Core___Buoi_7Context (DbContextOptions<Enterty_Core___Buoi_7Context> options)
            : base(options)
        {
        }

        public DbSet<Enterty_Core___Buoi_7.Models.Category> Category { get; set; } = default!;
        public DbSet<Enterty_Core___Buoi_7.Models.Product> Product { get; set; } = default!;
    }
}
