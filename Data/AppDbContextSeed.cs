using ForgeTrackerAPI.Models;
using System.Text.Json;

namespace ForgeTrackerAPI.Data
{
    public class AppDbContextSeed
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if(!context.Exercises.Any())
            {
                var exercisesData = File.ReadAllText("Data/SeedData/exercises.json");

                var exercises = JsonSerializer.Deserialize<List<Exercise>>(exercisesData);

                foreach(var item in exercises)
                {
                    context.Exercises.Add(item);
                }
                await context.SaveChangesAsync();
            }

            if(!context.MuscleGroups.Any())
            {
                var muscleGroupsData = File.ReadAllText("Data/SeedData/muscleGroups.json");

                var muscleGroups = JsonSerializer.Deserialize<List<MuscleGroup>>(muscleGroupsData);

                foreach(var item in muscleGroups)
                {
                    context.MuscleGroups.Add(item);
                }
                await context.SaveChangesAsync();
            }
            
        }
    }
}
