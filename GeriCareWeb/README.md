# GERI Care – Appointment Booking

ASP.NET Core 8 MVC. No NuGet packages required.

    dotnet run
    # open the URL printed in the console, e.g. http://localhost:5000

- Booking page: `/Appointments/Book` (also `/Appointments/Book?doctorId=3`)
- Appointments are saved to `App_Data/appointments.json`. Slot check and save happen under one lock, so two people cannot book the same doctor and time.
- Doctors, departments and locations come from gericare.in and live in `Services/ClinicStore.cs`.
- Brand colours and type size: top of `wwwroot/css/site.css`.
