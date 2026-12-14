using HospitalAppointmentsMVC.Models;

namespace HospitalAppointmentsMVC.ViewModels;

public record DashboardViewModel(
    int DoctorCount,
    int PatientCount,
    int TodayCount,
    decimal FeesCollected,
    List<Appointment> RecentAppointments);
