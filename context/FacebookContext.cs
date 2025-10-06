using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace facebook.context
{
    public class FacebookContext : DbContext
    {
        public FacebookContext(DbContextOptions<FacebookContext> options) : base(options)
        {
        }

        // Exemplo de DbSet:
        public DbSet<Usuario> Usuarios { get; set; }
    }

}