using System.ComponentModel.DataAnnotations;

namespace HospitalAppointmentsMVC.Models;

public class Doctor
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Specialization { get; set; } = string.Empty;

    [Range(100, 10_000)]
    public decimal Fee { get; set; }

    public List<Appointment> Appointments { get; set; } = new();
}
