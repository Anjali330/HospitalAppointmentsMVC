using System.ComponentModel.DataAnnotations;

namespace HospitalAppointmentsMVC.Models;

public class Patient
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(10)]
    public string Phone { get; set; } = string.Empty;

    [Range(0, 120)]
    public int Age { get; set; }

    public List<Appointment> Appointments { get; set; } = new();
}
