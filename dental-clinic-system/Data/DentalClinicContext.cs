using System;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using Dclinic__system.Models;

namespace Dclinic__system.Data
{
    public class DentalClinicContext : DbContext
    {
        // Constructor - uses connection string named "DentalClinicConnection" from App.config
        public DentalClinicContext() : base("name=DentalClinicConnection")
        {
            // Disable lazy loading and proxy creation to avoid UI type detection
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
            
            // Set initializer to recreate database if model changes
            Database.SetInitializer(new ForceDropInitializer());
        }

        // DbSets for all entities - ONLY our domain entities
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Models.Treatment> Treatments { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // إزالة جميع الـ Conventions الافتراضية التي قد تسبب مشاكل
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
            modelBuilder.Conventions.Remove<ManyToManyCascadeDeleteConvention>();

            // تسجيل الـ entities بشكل صريح فقط
            var typesToRegister = new Type[]
            {
                typeof(Patient),
                typeof(Doctor),
                typeof(Appointment),
                typeof(Treatment),
                typeof(User),
                typeof(Prescription)
            };

            // Configure Patient entity
            modelBuilder.Entity<Patient>()
                .ToTable("PatientTbl")
                .HasKey(p => p.PatId);

            modelBuilder.Entity<Patient>()
                .Property(p => p.PatName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Patient>()
                .Property(p => p.PatPhone)
                .IsRequired()
                .HasMaxLength(20);

            // Configure Doctor entity
            modelBuilder.Entity<Doctor>()
                .ToTable("DoctorTbl")
                .HasKey(d => d.DocId);

            modelBuilder.Entity<Doctor>()
                .Property(d => d.DocName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Doctor>()
                .Property(d => d.DocPhone)
                .IsRequired()
                .HasMaxLength(20);

            // Configure Appointment entity
            modelBuilder.Entity<Appointment>()
                .ToTable("AppointmentTbl")
                .HasKey(a => a.ApId);

            modelBuilder.Entity<Appointment>()
                .Property(a => a.PatientName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Appointment>()
                .Property(a => a.DoctorName)
                .IsRequired()
                .HasMaxLength(100);

            // Configure Treatment entity
            modelBuilder.Entity<Models.Treatment>()
                .ToTable("TreatmentTbl")
                .HasKey(t => t.TreatId);

            modelBuilder.Entity<Models.Treatment>()
                .Property(t => t.TreatName)
                .IsRequired()
                .HasMaxLength(100);

            // Configure User entity
            modelBuilder.Entity<User>()
                .ToTable("UserTbl")
                .HasKey(u => u.UserId);

            modelBuilder.Entity<User>()
                .Property(u => u.UserName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<User>()
                .Property(u => u.UserPassword)
                .IsRequired()
                .HasMaxLength(100);

            // Configure Prescription entity
            modelBuilder.Entity<Prescription>()
                .ToTable("PrescriptionTbl")
                .HasKey(p => p.PrescId);

            modelBuilder.Entity<Prescription>()
                .Property(p => p.PatName)
                .IsRequired()
                .HasMaxLength(50);

            base.OnModelCreating(modelBuilder);
        }
    }

    // Custom Initializer to force drop database even if in use
    public class ForceDropInitializer : DropCreateDatabaseIfModelChanges<DentalClinicContext>
    {
        public override void InitializeDatabase(DentalClinicContext context)
        {
            if (context.Database.Exists())
            {
                try
                {
                    // Set to Single User Mode to close all other connections
                    context.Database.ExecuteSqlCommand(TransactionalBehavior.DoNotEnsureTransaction,
                        $"ALTER DATABASE [{context.Database.Connection.Database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE");
                }
                catch (Exception)
                {
                    // Ignore if fails (e.g. if we don't have permission or it's already single user)
                }
            }
            base.InitializeDatabase(context);
        }
    }
}
