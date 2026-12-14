using HospitalAppointmentsMVC.Data;
using HospitalAppointmentsMVC.Models;
using HospitalAppointmentsMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentsMVC.Controllers;

public class PatientsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var patients = await db.Patients.OrderBy(patient => patient.Name).ToListAsync();
        return View(patients);
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new PatientFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PatientFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);

        var patient = new Patient { Name = model.Name.Trim(), Phone = model.Phone.Trim(), Age = model.Age };
        db.Patients.Add(patient);
        await db.SaveChangesAsync();
        TempData["Success"] = $"{patient.Name} was added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var patient = await db.Patients.FindAsync(id);
        if (patient is null) return NotFound();

        return View("Form", new PatientFormViewModel
        {
            Id = patient.Id,
            Name = patient.Name,
            Phone = patient.Phone,
            Age = patient.Age
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PatientFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View("Form", model);

        var patient = await db.Patients.FindAsync(id);
        if (patient is null) return NotFound();

        patient.Name = model.Name.Trim();
        patient.Phone = model.Phone.Trim();
        patient.Age = model.Age;
        await db.SaveChangesAsync();
        TempData["Success"] = $"{patient.Name} was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var patient = await db.Patients.FindAsync(id);
        if (patient is null) return NotFound();

        ViewBag.AppointmentCount = await db.Appointments.CountAsync(appointment => appointment.PatientId == id);
        return View(patient);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var patient = await db.Patients.FindAsync(id);
        if (patient is null) return NotFound();
        if (await db.Appointments.AnyAsync(appointment => appointment.PatientId == id))
        {
            TempData["Error"] = "This patient has appointments and can't be deleted.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        db.Patients.Remove(patient);
        await db.SaveChangesAsync();
        TempData["Success"] = $"{patient.Name} was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
