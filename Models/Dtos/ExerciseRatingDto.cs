namespace ForgeTrackerAPI.Models.Dtos
{
    public class ExerciseRatingDto
    {
        public int ExerciseId { get; set; }
        //delta musi wynosić 1 lub -1
        public int Delta { get; set; }
    }
}