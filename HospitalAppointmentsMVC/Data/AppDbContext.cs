using HospitalAppointmentsMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentsMVC.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Doctor>().Property(doctor => doctor.Name).HasMaxLength(100);
        modelBuilder.Entity<Doctor>().Property(doctor => doctor.Specialization).HasMaxLength(60);
        modelBuilder.Entity<Doctor>().Property(doctor => doctor.Fee).HasPrecision(18, 2);
        modelBuilder.Entity<Patient>().Property(patient => patient.Name).HasMaxLength(100);
        modelBuilder.Entity<Patient>().Property(patient => patient.Phone).HasMaxLength(10);
        modelBuilder.Entity<Appointment>().Property(appointment => appointment.Reason).HasMaxLength(200);
        modelBuilder.Entity<Appointment>().Property(appointment => appointment.Fee).HasPrecision(18, 2);

        modelBuilder.Entity<Appointment>()
            .HasOne(appointment => appointment.Doctor)
            .WithMany(doctor => doctor.Appointments)
            .HasForeignKey(appointment => appointment.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(appointment => appointment.Patient)
            .WithMany(patient => patient.Appointments)
            .HasForeignKey(appointment => appointment.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasIndex(appointment => new { appointment.DoctorId, appointment.AppointmentTime })
            .IsUnique()
            .HasFilter("[Status] <> 3");

        modelBuilder.Entity<Doctor>().HasData(
            new Doctor { Id = 1, Name = "Dr. Asha Rao", Specialization = "General Physician", Fee = 500m },
            new Doctor { Id = 2, Name = "Dr. Vikram Mehta", Specialization = "Cardiologist", Fee = 1200m },
            new Doctor { Id = 3, Name = "Dr. Neha Kulkarni", Specialization = "Dermatologist", Fee = 800m },
            new Doctor { Id = 4, Name = "Dr. Kiran Shah", Specialization = "ENT Specialist", Fee = 600m },
            new Doctor { Id = 5, Name = "Dr. Arjun Nair", Specialization = "Orthopedist", Fee = 900m });

        modelBuilder.Entity<Patient>().HasData(
            new Patient { Id = 1, Name = "Amit Sharma", Phone = "9800000001", Age = 32 },
            new Patient { Id = 2, Name = "Sneha Patil", Phone = "9800000002", Age = 27 },
            new Patient { Id = 3, Name = "Rohan Joshi", Phone = "9800000003", Age = 41 });
    }
}
