using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data
{
    public class NZWalksDBContext : DbContext
    {
        public NZWalksDBContext(DbContextOptions<NZWalksDBContext> dbContextOptions) : base(dbContextOptions)
        {
        }

        DbSet<Walks> Walks { get; set; }
        DbSet<Difficulty> Difficulties { get; set; }
        DbSet<Region> Regions{ get; set; }

    }
}
