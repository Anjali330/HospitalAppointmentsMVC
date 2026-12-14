# Hospital Appointments MVC

An ASP.NET Core MVC clinic appointment manager built with .NET 10, Entity Framework Core, and SQL Server Express.

## Features

- Clinic dashboard with doctor and patient counts, today's appointments, completed-visit fees, and recent bookings.
- Doctor and patient directories with create, edit, and delete workflows.
- Appointment booking with 30-minute clinic slots, future-date validation, and doctor/patient selection.
- Appointment status tracking: Booked → Confirmed → Completed, or Cancelled.
- Duplicate-slot protection, saved consultation-fee snapshots, and safe deletion for doctors and patients with appointments.
- Responsive clinic-themed interface.

## Requirements

- .NET 10 SDK
- SQL Server Express running as the `SQLEXPRESS` instance

The default connection string is configured in `HospitalAppointmentsMVC/appsettings.json` and targets `HospitalAppointmentsDb` on `localhost`. Update it if your SQL Server instance or database name is different.

## Run the application

From the solution root, run:

```powershell
dotnet run --project .\HospitalAppointmentsMVC\HospitalAppointmentsMVC.csproj
```

The application applies EF Core migrations at startup and seeds five doctors and three patients on first database creation. Open the URL printed in the terminal.

Alternatively, open `HospitalAppointmentsMVC.slnx` in Visual Studio and run the `HospitalAppointmentsMVC` project.
