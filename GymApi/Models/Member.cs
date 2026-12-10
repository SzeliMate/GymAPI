namespace GymApi.Models
{
    public class Member
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int BirthYear { get; set; }
        public DateTime RegTime { get; set; }
        public List<MemberLesson> MemberLessons { get; set; } = new();
    }
}
