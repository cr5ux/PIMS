using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Patient_IMS.Models;
using PIMS.Models;
using System.Collections.Generic;

namespace Patient_IMS.Data
{
    public class DataContext :IdentityDbContext
    {
        public DataContext()
        {
        }
        public DataContext(DbContextOptions<DataContext> opts) : base(opts)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=[Server Name];Database=PIMS;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");
        }

        public DbSet<Diagnosis> Diagnosis { get; set; }
        public DbSet<MedicalProfessionals> MedicalProfessionals { get; set; } //Identity User
        public DbSet<MedicalHistory> MedicalHistory { get; set; }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Test> Test { get; set; }
        public DbSet<Vaccine> Vaccines { get; set; }
        public DbSet<Visitation> Visitations { get; set; }
        public DbSet<Vital> Vitals { get; set; }
        public DbSet<TestResult> TestResults { get; set; }
        public DbSet<PatientVaccine> PatientVaccines { get; set; }

        public DbSet<Message> Message { get; set; }


        public DbSet<Shift> Shift { get; set; }
        public DbSet<ShiftDetails> ShiftDetail { get; set; }
        public DbSet<DoctorShift> DoctorShift { get; set; }

    }
}
