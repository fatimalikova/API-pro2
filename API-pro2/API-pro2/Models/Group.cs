namespace API_pro2.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }
        List<Student> Students { get; set; } = new List<Student>();
    }
}
