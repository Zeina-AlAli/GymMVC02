using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymManagementSystem.DataSeeding
{
    public class GymDataSeeding
    {

        public static async Task SeedAsync(GymContext dbContext, string seedFolderPath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if(!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>("Plans.json", seedFolderPath);
                    if(plans.Count > 0)
                    {
                        await dbContext.Plans.AddRangeAsync(plans, ct);
                        logger.LogInformation("Plans seeded successfully.");
                    }
                    if(dbContext.ChangeTracker.HasChanges())
                    {
                        await dbContext.SaveChangesAsync(ct);
                    }
                }   
            }catch(Exception ex)
            {
                logger.LogError("An error occurred while seeding Plans.");
                throw;
            }
        }
        private static List<T> LoadDataFromJsonFile<T>(string fileName, string folderPath)
        { 
            //var path= $"{folderPath}/{fileName}";
            //var path = folderPath +"\\" + fileName;
            var filePath = Path.Combine(folderPath, fileName);
            if(!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            var jsonData = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(jsonData, options)?? [];
        }
    }
}
