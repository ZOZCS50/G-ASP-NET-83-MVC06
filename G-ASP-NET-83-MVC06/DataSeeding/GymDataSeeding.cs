using G_ASP_NET_83_MVC06.Contexts;
using G_ASP_NET_83_MVC06.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace G_ASP_NET_83_MVC05.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext gymDbContext,string seedPath,CancellationToken ct=default)
        {
            try
            {
                if (!await gymDbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", seedPath);

                    gymDbContext.Plans.AddRange(plans);
                    await gymDbContext.SaveChangesAsync(ct);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName,string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);
            if(!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Seed File Not Found : {filePath}");
            }

            var jsonData = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData,options) ?? [];
            
        }
    }
}
