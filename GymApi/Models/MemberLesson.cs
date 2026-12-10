namespace GymApi.Models
{
    public class MemberLesson
    {
        public Guid MemberId { get; set; }
        public Guid LessonId { get; set; }
        public Member? Member { get; set; }
        public Lessons? Lesson { get; set; }
    }
}