using ForgeTrackerAPI.Data;
using ForgeTrackerAPI.Models;
using ForgeTrackerAPI.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForgeTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExerciseController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        private readonly IWebHostEnvironment _env;

        public ExerciseController(AppDbContext appDbContext, IWebHostEnvironment env) 
        {
            _appDbContext = appDbContext;
            _env = env;
        }

        [HttpGet]
        public async Task<ActionResult<Exercise>> GetExercises()
        {
            var exercises = await _appDbContext.Exercises
                .ToListAsync();

            return Ok(exercises);
        }

        [HttpPost]
        public async Task<IActionResult> CreateExercise([FromForm] ExerciseCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Name is required.");

            if (string.IsNullOrWhiteSpace(dto.Description))
                return BadRequest("Description is required.");

            if (string.IsNullOrWhiteSpace(dto.MuscleGroup))
                return BadRequest("Muscle group is required.");

            if (dto.Image == null)
                return BadRequest("Image file is required.");

            var allowedTypes = new[] { "image/jpeg", "image/png", "image/jpg" };

            if (!allowedTypes.Contains(dto.Image.ContentType))
                return BadRequest("Unsupported file type. Only JPG and PNG allowed.");

            if (dto.Image.Length > 5 * 1024 * 1024)
                return BadRequest("Image too large (max 5MB).");

            string wwwrootPath = _env.WebRootPath;
            string imagesFolder = Path.Combine(wwwrootPath, "images");

            if (!Directory.Exists(imagesFolder))
                Directory.CreateDirectory(imagesFolder);

            string extension = Path.GetExtension(dto.Image.FileName);
            string fileName = $"{Guid.NewGuid()}{extension}";
            string fullPath = Path.Combine(imagesFolder, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await dto.Image.CopyToAsync(stream);
            }

            string imageUrl = $"{Request.Scheme}://{Request.Host}/images/{fileName}";

            var exercise = new Exercise
            {
                Name = dto.Name,
                Description = dto.Description,
                MuscleGroup = dto.MuscleGroup,
                ImageUrl = imageUrl,
                Rating = 0
            };

            _appDbContext.Exercises.Add(exercise);
            await _appDbContext.SaveChangesAsync();

            return Ok(exercise);
        }

        [HttpPost]
        [Route("rating")]
        public async Task<ActionResult<Exercise>> RateExercise([FromBody] ExerciseRatingDto dto) 
        {
            if (dto == null)
                return BadRequest("Request body is required.");

            if (dto.Delta != 1 && dto.Delta != -1)
                return BadRequest("Delta must be 1 or -1.");

            var exercise = await _appDbContext.Exercises.FindAsync(dto.ExerciseId);

            if (exercise == null)
                return NotFound($"Exercise {dto.ExerciseId} not found.");

            exercise.Rating += dto.Delta;

            await _appDbContext.SaveChangesAsync();

            return Ok(exercise);
        }

    }
}
