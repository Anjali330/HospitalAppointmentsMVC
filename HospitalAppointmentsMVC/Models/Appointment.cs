using System.ComponentModel.DataAnnotations;

namespace HospitalAppointmentsMVC.Models;

public class Appointment
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    public DateTime AppointmentTime { get; set; }

    [Required, StringLength(200)]
    public string Reason { get; set; } = string.Empty;

    public decimal Fee { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Booked;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
