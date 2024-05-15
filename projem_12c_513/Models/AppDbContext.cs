using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace projem_12c_513.Models
{
    public class AppDbContext : DbContext
    {

        public DbSet<Daire> Daire { get; set; }

        public DbSet<GelirGider> GelirGiderler { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;AttachDbFileName=|DataDirectory|Db.mdf;")
                .UseLazyLoadingProxies();
        }
    }
}
