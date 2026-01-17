namespace ForgeTrackerAPI.Models
{
    public class Exercise : BaseModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string MuscleGroup { get; set; }
        public int Rating { get; set; } = 0;
        public string ImageUrl { get; set; }
    }
}
