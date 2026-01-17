public class ExerciseCreateDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string MuscleGroup { get; set; }
    public IFormFile Image { get; set; }   
}