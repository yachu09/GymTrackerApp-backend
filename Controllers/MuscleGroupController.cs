using ForgeTrackerAPI.Data;
using ForgeTrackerAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForgeTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MuscleGroupController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public MuscleGroupController(AppDbContext appDbContext) 
        {
            _appDbContext = appDbContext;
        }

        [HttpGet]
        public async Task<ActionResult<MuscleGroup>> GetMuscleGroups()
        {
            var muscleGroups = await _appDbContext.MuscleGroups
                .ToListAsync();

            return Ok(muscleGroups);
        }
    }
}
