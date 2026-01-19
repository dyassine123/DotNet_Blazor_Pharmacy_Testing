using Audit.Core;
using Audit.EntityFramework;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjetExamen.Models;

namespace ProjetExamen.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options
        ) : base(options)
        {
        }

        public DbSet<Pharmacist> Pharmacists { get; set; }
        public DbSet<PharmacistAccount> PharmacistAccounts { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Medication> Medications { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<PrescriptionDetail> PrescriptionDetails { get; set; }
        public DbSet<MedicationTracking> MedicationTrackings { get; set; }
        public DbSet<PrescriptionAudit> PrescriptionAudits { get; set; }
        public DbSet<StockTransaction> StockTransactions { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Prescription>()
                .HasMany(p => p.Details)
                .WithOne(d => d.Prescription)
                .HasForeignKey(d => d.PrescriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Prescription>()
                .HasMany(p => p.Audits)
                .WithOne(a => a.Prescription)
                .HasForeignKey(a => a.PrescriptionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<StockTransaction>()
                .HasOne(st => st.Medication)
                .WithMany(m => m.StockTransactions)
                .HasForeignKey(st => st.MedicationId);

            builder.Entity<PrescriptionAudit>()
                .HasOne(a => a.Pharmacist)
                .WithMany()
                .HasForeignKey(a => a.PharmacistId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
