using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalAppointmentsMVC.ViewModels;

public class BookAppointmentViewModel
{
    [Required(ErrorMessage = "Please choose a doctor.")]
    [Display(Name = "Doctor")]
    public int? DoctorId { get; set; }

    [Required(ErrorMessage = "Please choose a patient.")]
    [Display(Name = "Patient")]
    public int? PatientId { get; set; }

    [Required(ErrorMessage = "Please choose a date.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date")]
    public DateTime? Date { get; set; }

    [Required(ErrorMessage = "Please choose a time slot.")]
    [Display(Name = "Time")]
    public string? Time { get; set; }

    [Required(ErrorMessage = "Please write the reason for the visit.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Reason must be 3 to 200 characters.")]
    [Display(Name = "Reason for visit")]
    public string Reason { get; set; } = string.Empty;

    [ValidateNever] public List<SelectListItem> Doctors { get; set; } = new();
    [ValidateNever] public List<SelectListItem> Patients { get; set; } = new();
    [ValidateNever] public List<SelectListItem> TimeSlots { get; set; } = new();
}
