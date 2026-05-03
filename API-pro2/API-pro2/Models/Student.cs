using System.Text.RegularExpressions;

namespace API_pro2.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public Group Group { get; set; }
        public int GroupId { get; set; }
    }
}
