using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<PassedInterview>().Property(p => p.Questions).HasColumnType("jsonb");
            modelBuilder.Entity<PassedInterview>()
                .Property(e => e.Questions)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
                    v => JsonSerializer.Deserialize<List<Question>>(v, (JsonSerializerOptions)null!) ?? new List<Question>());
        }

        public DbSet<PassedInterview> PassedInterviews { get; set; }
    }
}
