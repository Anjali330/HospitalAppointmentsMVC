using HospitalAppointmentsMVC.Data;
using HospitalAppointmentsMVC.Models;
using HospitalAppointmentsMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentsMVC.Controllers;

public class DoctorsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var doctors = await db.Doctors.OrderBy(doctor => doctor.Name).ToListAsync();
        return View(doctors);
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new DoctorFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DoctorFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);

        var doctor = new Doctor
        {
            Name = model.Name.Trim(),
            Specialization = model.Specialization.Trim(),
            Fee = model.Fee
        };
        db.Doctors.Add(doctor);
        await db.SaveChangesAsync();
        TempData["Success"] = $"{doctor.Name} was added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var doctor = await db.Doctors.FindAsync(id);
        if (doctor is null) return NotFound();

        return View("Form", new DoctorFormViewModel
        {
            Id = doctor.Id,
            Name = doctor.Name,
            Specialization = doctor.Specialization,
            Fee = doctor.Fee
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DoctorFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View("Form", model);

        var doctor = await db.Doctors.FindAsync(id);
        if (doctor is null) return NotFound();

        doctor.Name = model.Name.Trim();
        doctor.Specialization = model.Specialization.Trim();
        doctor.Fee = model.Fee;
        await db.SaveChangesAsync();
        TempData["Success"] = $"{doctor.Name} was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var doctor = await db.Doctors.FindAsync(id);
        if (doctor is null) return NotFound();

        ViewBag.AppointmentCount = await db.Appointments.CountAsync(appointment => appointment.DoctorId == id);
        return View(doctor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var doctor = await db.Doctors.FindAsync(id);
        if (doctor is null) return NotFound();
        if (await db.Appointments.AnyAsync(appointment => appointment.DoctorId == id))
        {
            TempData["Error"] = "This doctor has appointments and can't be deleted.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        db.Doctors.Remove(doctor);
        await db.SaveChangesAsync();
        TempData["Success"] = $"{doctor.Name} was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
