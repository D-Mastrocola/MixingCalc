using Microsoft.EntityFrameworkCore;
using MixingCalc.Models;

namespace MixingCalc.Data
{
    public class MixingCalcDbContext : DbContext
    {
        public DbSet<Tank> Tanks { get; set; }

        public MixingCalcDbContext(DbContextOptions<MixingCalcDbContext> options) 
            : base(options)
        {
            
        }
    }
}
