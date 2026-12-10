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
                    return StatusCode(404, new { message = "Tag vagy az óra nem található", result = (object?)null });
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
        [HttpDelete("removeLesson")]
        public async Task<IActionResult> RemoveLesson([FromBody] DeleteLessonDTO dto)
        {
            try
            {
                var member = await _context.Members.FindAsync(dto.Id);
                var lesson = await _context.Lessons.FindAsync(dto.Id);

                if (member == null || lesson == null)
                {
                    return StatusCode(404, new { message = "Tag vagy az óra nem található", result = (object?)null });
                }

                var existing = await _context.MemberLessons.FindAsync(dto.Id, dto.Id);
                if (existing == null)
                {
                    return StatusCode(404, new { message = "A kapcsolat nem található", result = (object?)null });
                }

                _context.MemberLessons.Remove(existing);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Sikeres törlés", result = dto });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { message = "Hiba történt", result = (object?)null });
            }
        }
        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> GetAllMembersAndLessons()
        {
            try
            {
                var members = await _context.Members
                    .Include(m => m.MemberLessons)
                    .ThenInclude(ml => ml.Lesson)
                    .ToListAsync();

                var result = members.Select(m => new MemberWithLessonsDTO
                {
                    Id = m.Id,
                    Name = m.Name,
                    Email = m.Email,
                    City = m.City,
                    BirthYear = m.BirthYear,
                    RegTime = m.RegTime,
                    Lessons = m.MemberLessons.Select(ml => ml.Lesson!).ToList()
                }).ToList();

                return StatusCode(200 ,new { message = "Sikeres lekérdezés", result });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { message = "Hiba történt", result = (object?)null });
            }
        }
        [HttpGet("memberAndLessonsById")]
        public async Task<IActionResult> GetMemberAndLessons([FromQuery] GetMemberById dto)
        {
            try
            {
                var member = await _context.Members
                    .Include(m => m.MemberLessons)
                    .ThenInclude(ml => ml.Lesson)
                    .FirstOrDefaultAsync(m => m.Id == dto.Id);

                if (member == null)
                {
                    return StatusCode(404, new { message = "A tag nem található", result = (object?)null });
                }

                var result = new MemberWithLessonsDTO
                {
                    Id = member.Id,
                    Name = member.Name,
                    Email = member.Email,
                    City = member.City,
                    BirthYear = member.BirthYear,
                    RegTime = member.RegTime,
                    Lessons = member.MemberLessons.Select(ml => ml.Lesson!).ToList()
                };

                return StatusCode(200, new { message = "Sikeres lekérdezés", result });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { message = "Hiba történt", result = (object?)null });
            }
        }
    }
}