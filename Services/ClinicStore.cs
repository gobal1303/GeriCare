using System.Text.Json;
using GeriCare.Models;

namespace GeriCare.Services;

/// Holds reference data and persists appointments to App_Data/appointments.json.
/// Swap this class for an EF Core / SQL Server implementation when you are ready.
public class ClinicStore
{
    public static readonly IReadOnlyList<Doctor> Doctors = new[]
    {
        new Doctor(1, "Dr. N. Lakshmipathy Ramesh", "Senior Consultant Geriatrician"),
        new Doctor(2, "Dr. V. Srinivas", "Senior Consultant Geriatrician"),
        new Doctor(3, "Dr. R. Magesh", "Senior Consultant Geriatrician"),
        new Doctor(4, "Dr. Vasanth Karthikeyan", "Senior Consultant Geriatrician"),
        new Doctor(5, "Dr. K. Anupama", "Senior Consultant Geriatrician"),
        new Doctor(6, "Dr. V. Arulmozhiselvan", "Senior Consultant Geriatrician"),
        new Doctor(7, "Dr. Ritika Reddy", "Senior Consultant Geriatrician"),
        new Doctor(8, "Dr. Indumathy Rajasekaran", "Senior Consultant Geriatrician"),
    };

    public static readonly IReadOnlyList<Location> Locations = new[]
    {
        new Location(1, "T. Nagar", "No.8, Dr. Nair Road, Behind Vani Mahal, T. Nagar, Chennai - 600 017"),
        new Location(2, "Adambakkam", "100 Feet Velachery Inner Ring Road, Ward F, Block 17, Adambakkam, Chennai - 600 088"),
    };

    public static readonly string[] Departments =
    {
        "Geriatric Medicine", "Geriatric Cardiology", "Ortho Geriatrics", "Geriatric Surgery", "Geriatric Neurology",
        "Nephrology", "Geriatric Urology", "Geriatric Oncology", "Pulmonology", "Gastroenterology",
        "Geriatric ICU & Emergency", "Vascular Surgery", "Laboratory", "Geriatric Psychiatry", "Dermatology",
        "Ophthalmology", "Plastic Surgery", "ENT", "Geriatric Physiotherapy",
    };

    static readonly TimeOnly[] AllSlots = Enumerable.Range(0, 16).Select(i => new TimeOnly(9, 0).AddMinutes(30 * i)).ToArray();
    static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    readonly object _lock = new();
    readonly string _path;
    readonly List<Appointment> _items;

    public ClinicStore(IWebHostEnvironment env)
    {
        var dir = Path.Combine(env.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dir);
        _path = Path.Combine(dir, "appointments.json");
        _items = File.Exists(_path)
            ? JsonSerializer.Deserialize<List<Appointment>>(File.ReadAllText(_path)) ?? new()
            : new();
    }

    // Hospital clock: India Standard Time (UTC+5:30), independent of server time zone.
    public static DateTime NowIst => DateTime.UtcNow.AddHours(5.5);
    public static DateOnly Today => DateOnly.FromDateTime(NowIst);
    public static Doctor? FindDoctor(int id) => Doctors.FirstOrDefault(d => d.Id == id);
    public static Location? FindLocation(int id) => Locations.FirstOrDefault(l => l.Id == id);

    public IReadOnlyList<TimeOnly> FreeSlots(int doctorId, DateOnly date)
    {
        lock (_lock) return FreeSlotsUnlocked(doctorId, date);
    }

    IReadOnlyList<TimeOnly> FreeSlotsUnlocked(int doctorId, DateOnly date)
    {
        var taken = _items.Where(a => a.DoctorId == doctorId && a.Date == date).Select(a => a.Time).ToHashSet();
        var earliest = date == Today ? TimeOnly.FromDateTime(NowIst).AddMinutes(30) : TimeOnly.MinValue;
        return AllSlots.Where(t => !taken.Contains(t) && (date != Today || t >= earliest)).ToList();
    }

    /// Returns null when the slot is no longer available (checked and saved under one lock, so no double booking).
    public Appointment? TryBook(Appointment a)
    {
        lock (_lock)
        {
            if (!FreeSlotsUnlocked(a.DoctorId, a.Date).Contains(a.Time)) return null;
            a.Reference = "GC" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
            _items.Add(a);
            File.WriteAllText(_path, JsonSerializer.Serialize(_items, Json));
            return a;
        }
    }

    public Appointment? Find(string reference)
    {
        lock (_lock) return _items.FirstOrDefault(a => a.Reference.Equals(reference, StringComparison.OrdinalIgnoreCase));
    }
}
