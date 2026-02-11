namespace Homework.Models
{
    public class Students
    {
        public string StudentId { get; set; } = "";
        public string Name { get; set; } = "";
        public string Surname { get; set; } = "";
        public bool Signed { get; set; }
        public DateTime? SignedAt { get; set; }

    }
}