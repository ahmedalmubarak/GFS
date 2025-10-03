using Microsoft.EntityFrameworkCore;
using FinancialDocumentForm.Models;

namespace FinancialDocumentForm.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<FinancialDocument> FinancialDocuments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<FinancialDocument>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.RecipientTitle).HasMaxLength(50);
                entity.Property(e => e.FinancialApprovalNumber).HasMaxLength(100);
                entity.Property(e => e.Subject).HasMaxLength(500);
                entity.Property(e => e.PersonName).HasMaxLength(200);
                entity.Property(e => e.Amount).HasMaxLength(100);
                entity.Property(e => e.SecondAmount).HasMaxLength(100);
                entity.Property(e => e.Name).HasMaxLength(200);
                entity.Property(e => e.BankNumber).HasMaxLength(100);
                entity.Property(e => e.PhoneNumber).HasMaxLength(50);
                entity.Property(e => e.FinalName).HasMaxLength(200);
                entity.Property(e => e.Account).HasMaxLength(200);
                entity.Property(e => e.FiscalYear).HasMaxLength(50);
            });
        }
    }
}
