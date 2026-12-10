using GymApi.Data;
using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("newLesson")]
        public async Task<IActionResult> CreateLesson([FromBody] CreateLessonDTO dto)
        {
            try
            {
                if (dto == null || string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Trainer))
                {
                    return StatusCode(400, new { message = "Minden mező kitöltése kötelező.", result = (object?)null });
                }

                bool exists = await _context.Lessons.AnyAsync(l => l.Name == dto.Name && l.Trainer == dto.Trainer);
                if (exists)
                {
                    return StatusCode(409, new { message = "Ez az óra már létezik.", result = (object?)null });
                }

                var newLesson = new Lessons
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Trainer = dto.Trainer,
                    DurationMinutes = dto.DurationMinutes,
                    Level = dto.Level,
                    RegTime = DateTime.UtcNow
                };

                _context.Lessons.Add(newLesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Az óra sikeresen létrehozva.", result = newLesson });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { message = "Hiba történt a mentés során.", result = (object?)null });
            }
        }

        [HttpGet("allLesson")]
        public async Task<IActionResult> GetAllLessons()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();

                if (lessons.Count == 0)
                {
                    return StatusCode(404,new { message = "Nem találhatók órák.", result = lessons });
                }

                return Ok(new { message = "Sikeres lekérdezés.", result = lessons });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { message = "Hiba történt a lekérdezés során.", result = (object?)null });
            }
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetLesson([FromRoute] GetLessonById dto)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(dto.Id);

                if (lesson == null)
                {
                    return StatusCode(404, new { message = "Az óra nem található.", result = (object?)null });
                }

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = lesson });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { message = "Hiba történt a lekérdezés során.", result = (object?)null });
            }
        }
        [HttpPut("update")]
        public async Task<IActionResult> UpdateLesson([FromQuery] Guid id, [FromBody] UpdateLessonDTO dto)
        {
            try
            {
                if (dto == null || string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Trainer))
                {
                    return BadRequest(new { message = "Minden mező kitöltése kötelező.", result = (object?)null });
                }

                var lesson = await _context.Lessons.FindAsync(id);
                if (lesson == null)
                {
                    return NotFound(new { message = "Az óra nem található.", result = (object?)null });
                }

                bool exists = await _context.Lessons.AnyAsync(l => l.Id != id && l.Name == dto.Name && l.Trainer == dto.Trainer);
                if (exists)
                {
                    return Conflict(new { message = "Ez az óra már létezik.", result = (object?)null });
                }

                lesson.Name = dto.Name;
                lesson.Trainer = dto.Trainer;
                lesson.DurationMinutes = dto.DurationMinutes;
                lesson.Level = dto.Level;

                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Az óra sikeresen módosítva.", result = lesson });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { message = "Hiba történt", result = (object?)null });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromQuery] DeleteLessonDTO dto)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(dto.Id);
                if (lesson == null)
                {
                    return StatusCode(404, new { message = "Az óra nem található.", result = (object?)null });
                }

                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Az óra sikeresen törölve.", result = lesson });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { message = "Hiba történt", result = (object?)null });
            }
        }
    }
}