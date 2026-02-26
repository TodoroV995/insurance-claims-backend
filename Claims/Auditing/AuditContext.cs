using Microsoft.EntityFrameworkCore;

namespace Claims.Auditing
{
    public class AuditContext : DbContext
    {
        public AuditContext(DbContextOptions<AuditContext> options) : base(options)
        {
        }

        public DbSet<ClaimAudit> ClaimAudits { get; set; } = null!;
        public DbSet<CoverAudit> CoverAudits { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ClaimAudit>(e =>
            {
                // keep table naming stable + match migration expectation
                e.ToTable("ClaimAudits");
                e.Property(x => x.ClaimId).IsRequired();
                e.Property(x => x.HttpRequestType).IsRequired();
            });

            modelBuilder.Entity<CoverAudit>(e =>
            {
                e.ToTable("CoverAudits");
                e.Property(x => x.CoverId).IsRequired();
                e.Property(x => x.HttpRequestType).IsRequired();
            });
        }
    }
}