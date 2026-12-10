using GymApi.Data;
using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context;

        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("assignLesson")]
        public async Task<IActionResult> AssignLesson([FromBody] MemberLesson dto)
        {
            try
            {
                var member = await _context.Members.FindAsync(dto.MemberId);
                var lesson = await _context.Lessons.FindAsync(dto.LessonId);

                if (member == null || lesson == null)
                {
                    return StatusCode(404,new{ message = "Tag vagy az óra nem található", result = (object?)null });
                }

                var existing = await _context.MemberLessons.FindAsync(dto.MemberId, dto.LessonId);
                if (existing != null)
                {
                    return StatusCode(409, new { message = "Ez már létezik", result = (object?)null });
                }

                _context.MemberLessons.Add(new MemberLesson
                {
                    MemberId = dto.MemberId,
                    LessonId = dto.LessonId
                });
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Sikeres összerendelés", result = dto });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { message = "Hiba történt", result = (object?)null });
            }
        }
    }
}