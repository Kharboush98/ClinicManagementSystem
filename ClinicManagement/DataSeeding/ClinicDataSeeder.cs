using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicManagement.DataSeeding
{
    public class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext dbContext, string filesPath, ILogger logger, CancellationToken ct = default)
        {
            if(! await dbContext.Clinics.AnyAsync(ct))
            {
                var clinics = LoadFromJson<Clinic>(filesPath, "clinics.json");
                dbContext.Clinics.AddRange(clinics);
                logger.LogInformation($"Seeded {clinics.Count} clinics");
            }

            if (!await dbContext.Patients.AnyAsync(ct))
            {
                var patients = LoadFromJson<Patient>(filesPath, "patients.json");
                dbContext.Patients.AddRange(patients);
                logger.LogInformation($"Seeded {patients.Count} patients");
            }

            if (dbContext.ChangeTracker.HasChanges())
                await dbContext.SaveChangesAsync(ct);
        }

        private static List<T> LoadFromJson<T>(string folder, string fileName)
        {
            var filePath = Path.Combine(folder,  fileName);
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Seed file not found: {filePath}");

            var data = File.ReadAllText(filePath);

            var opt = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            opt.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data, opt) ?? [];
        }
    }
}
