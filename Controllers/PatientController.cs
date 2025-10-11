using DataExplorerAPI.Data;
using DataExplorerAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DataExplorerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        HealthDbContext _context;
        TSQLLLMService _sqlLllmService;

        public PatientController(HealthDbContext context, TSQLLLMService sqlService)
        {
            _context = context;
            _sqlLllmService = sqlService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                return Ok(await _context.Patients.ToListAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("search")]
        public async Task<IActionResult> Search([FromBody] string searchQuery)
        {
            try {
                string sqlQuery = await _sqlLllmService.CompleteChatAsync(searchQuery);
                var patients = await _context.Patients.FromSqlRaw(sqlQuery).ToListAsync();

                return Ok(patients);
            }
            catch (InvalidDataException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }   
        }
    }
}