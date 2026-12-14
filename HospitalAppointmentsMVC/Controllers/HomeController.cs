using System.Diagnostics;
using HospitalAppointmentsMVC.Data;
using HospitalAppointmentsMVC.Models;
using HospitalAppointmentsMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentsMVC.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var doctorCount = await db.Doctors.CountAsync();
        var patientCount = await db.Patients.CountAsync();
        var todayCount = await db.Appointments.CountAsync(appointment =>
            appointment.AppointmentTime >= today &&
            appointment.AppointmentTime < tomorrow &&
            appointment.Status != AppointmentStatus.Cancelled);
        var feesCollected = await db.Appointments
            .Where(appointment => appointment.Status == AppointmentStatus.Completed)
            .SumAsync(appointment => (decimal?)appointment.Fee) ?? 0m;
        var recentAppointments = await db.Appointments
            .Include(appointment => appointment.Doctor)
            .Include(appointment => appointment.Patient)
            .OrderByDescending(appointment => appointment.Id)
            .Take(5)
            .ToListAsync();

        return View(new DashboardViewModel(doctorCount, patientCount, todayCount, feesCollected, recentAppointments));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View(new ErrorViewModel { RequestId = requestId });
    }
}
