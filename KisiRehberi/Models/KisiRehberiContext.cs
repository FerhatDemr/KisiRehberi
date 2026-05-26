using Microsoft.EntityFrameworkCore;

namespace KisiRehberi.Models
{
    public class KisiRehberiContext: DbContext

    {
        public DbSet<Kisi> Kisiler { get; set; }
        public KisiRehberiContext(DbContextOptions<KisiRehberiContext> options) : base(options)
        {
        }
    }
}
