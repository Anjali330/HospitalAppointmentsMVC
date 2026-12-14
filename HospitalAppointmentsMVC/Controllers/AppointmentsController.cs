using System.Globalization;
using HospitalAppointmentsMVC.Data;
using HospitalAppointmentsMVC.Models;
using HospitalAppointmentsMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentsMVC.Controllers;

public class AppointmentsController(AppDbContext db) : Controller
{
    private static readonly string[] Slots =
    [
        "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30",
        "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30"
    ];

    public async Task<IActionResult> Index(AppointmentStatus? status)
    {
        IQueryable<Appointment> query = db.Appointments
            .Include(appointment => appointment.Doctor)
            .Include(appointment => appointment.Patient);
        if (status.HasValue && Enum.IsDefined(status.Value))
        {
            query = query.Where(appointment => appointment.Status == status.Value);
        }
        else if (status.HasValue)
        {
            return BadRequest();
        }

        ViewBag.ActiveStatus = status;
        var appointments = await query.OrderByDescending(appointment => appointment.AppointmentTime).ToListAsync();
        return View(appointments);
    }

    public async Task<IActionResult> Details(int id)
    {
        var appointment = await db.Appointments
            .Include(item => item.Doctor)
            .Include(item => item.Patient)
            .FirstOrDefaultAsync(item => item.Id == id);
        if (appointment is null) return NotFound();

        ViewBag.NextSteps = NextSteps(appointment.Status);
        return View(appointment);
    }

    [HttpGet]
    public async Task<IActionResult> Book()
    {
        var model = new BookAppointmentViewModel { Date = DateTime.Today.AddDays(1) };
        await FillDropdownsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(BookAppointmentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillDropdownsAsync(model);
            return View(model);
        }

        var doctor = await db.Doctors.FindAsync(model.DoctorId!.Value);
        if (doctor is null)
        {
            ModelState.AddModelError(nameof(model.DoctorId), "The selected doctor was not found.");
        }

        var patientExists = await db.Patients.AnyAsync(patient => patient.Id == model.PatientId!.Value);
        if (!patientExists)
        {
            ModelState.AddModelError(nameof(model.PatientId), "The selected patient was not found.");
        }

        if (model.Date!.Value.Date.AddDays(1) <= DateTime.Now)
        {
            ModelState.AddModelError(nameof(model.Date), "The appointment must be in the future.");
        }

        if (!Slots.Contains(model.Time, StringComparer.Ordinal))
        {
            ModelState.AddModelError(nameof(model.Time), "Please choose one of the available clinic time slots.");
        }

        if (!ModelState.IsValid)
        {
            await FillDropdownsAsync(model);
            return View(model);
        }

        var appointmentTime = model.Date.Value.Date.Add(TimeSpan.ParseExact(model.Time!, "hh\\:mm", CultureInfo.InvariantCulture));
        if (appointmentTime <= DateTime.Now)
        {
            ModelState.AddModelError(nameof(model.Time), "The appointment must be in the future.");
            await FillDropdownsAsync(model);
            return View(model);
        }

        var slotTaken = await db.Appointments.AnyAsync(appointment =>
            appointment.DoctorId == doctor!.Id &&
            appointment.AppointmentTime == appointmentTime &&
            appointment.Status != AppointmentStatus.Cancelled);
        if (slotTaken)
        {
            ModelState.AddModelError(nameof(model.Time), $"{doctor!.Name} is already booked at {model.Time} on {model.Date:dd MMM yyyy}.");
            await FillDropdownsAsync(model);
            return View(model);
        }

        var appointment = new Appointment
        {
            DoctorId = doctor!.Id,
            PatientId = model.PatientId!.Value,
            AppointmentTime = appointmentTime,
            Reason = model.Reason.Trim(),
            Fee = doctor.Fee,
            Status = AppointmentStatus.Booked,
            CreatedAt = DateTime.UtcNow
        };
        db.Appointments.Add(appointment);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (IsUniqueBookingViolation(exception))
        {
            db.Entry(appointment).State = EntityState.Detached;
            ModelState.AddModelError(nameof(model.Time), $"{doctor.Name} is already booked at {model.Time} on {model.Date:dd MMM yyyy}.");
            await FillDropdownsAsync(model);
            return View(model);
        }

        TempData["Success"] = "Appointment booked successfully.";
        return RedirectToAction(nameof(Details), new { id = appointment.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, AppointmentStatus newStatus)
    {
        var appointment = await db.Appointments.FindAsync(id);
        if (appointment is null) return NotFound();

        if (!NextSteps(appointment.Status).Contains(newStatus))
        {
            TempData["Error"] = "That status change is not allowed.";
            return RedirectToAction(nameof(Details), new { id });
        }

        appointment.Status = newStatus;
        await db.SaveChangesAsync();
        TempData["Success"] = $"Appointment marked as {newStatus}.";
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task FillDropdownsAsync(BookAppointmentViewModel model)
    {
        model.Doctors = await db.Doctors
            .OrderBy(doctor => doctor.Name)
            .Select(doctor => new SelectListItem($"{doctor.Name} · {doctor.Specialization} · ₹{doctor.Fee:N0}", doctor.Id.ToString()))
            .ToListAsync();
        model.Patients = await db.Patients
            .OrderBy(patient => patient.Name)
            .Select(patient => new SelectListItem($"{patient.Name} · {patient.Phone}", patient.Id.ToString()))
            .ToListAsync();
        model.TimeSlots = Slots
            .Select(slot => new SelectListItem(DateTime.ParseExact(slot, "HH:mm", CultureInfo.InvariantCulture).ToString("hh:mm tt"), slot))
            .ToList();
    }

    private static List<AppointmentStatus> NextSteps(AppointmentStatus status) => status switch
    {
        AppointmentStatus.Booked => [AppointmentStatus.Confirmed, AppointmentStatus.Cancelled],
        AppointmentStatus.Confirmed => [AppointmentStatus.Completed, AppointmentStatus.Cancelled],
        _ => []
    };

    private static bool IsUniqueBookingViolation(DbUpdateException exception) =>
        exception.GetBaseException() is SqlException { Number: 2601 or 2627 };
}
