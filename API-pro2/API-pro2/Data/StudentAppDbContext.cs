using API_pro2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace API_pro2.Data
{
    public class StudentAppDbContext(DbContextOptions<StudentAppDbContext> options) : DbContext(options)
    {

        public DbSet<Student> Students { get; set; }
        public DbSet<Group> Groups { get; set; }
    }
}
