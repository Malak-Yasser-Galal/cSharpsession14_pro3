using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;


namespace session14_pro3.Data
{
    public class HealthDbContext : DbContext
    {
        public HealthDbContext(DbContextOptions<HealthDbContext> options) : base(options)
        { }
        public DbSet<Entities.Patient> Patients { get; set; }
        public DbSet<Entities.Doctor> Doctors { get; set; }
        public DbSet<Entities.Appiontment> Appiontments { get; set; }

        //many to many(Dactor=>patient)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entities.Appiontment>()
                .HasKey(od => new { od.DoctorId, od.PatientId });//composite key

            modelBuilder.Entity<Entities.Appiontment>()
                .HasOne(a => a.Doctor)
                .WithMany(d => d.Appiontments)
                .HasForeignKey(a => a.DoctorId);
             modelBuilder.Entity<Entities.Appiontment>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.Appiontments)
                .HasForeignKey(a => a.PatientId);
        }
    }
    
}
