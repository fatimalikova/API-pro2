using API_pro2.Data;
using API_pro2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_pro2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController(StudentAppDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetaLLStudents()
        {
            var students = await _context.Students
           .Include(s => s.Group)
           .ToListAsync();

            return Ok(students);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _context.Students
                .Include(s => s.Group)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> CreateStudent(Student student)
        {
            var group = await _context.Groups.FindAsync(student.GroupId);
            if (group == null)
            {
                return NotFound();
            }
           await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetStudentById), new { id = student.Id }, student);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStudent(int id, Student student)
        {
            if (id != student.Id)
            {
                return BadRequest();
            }
            var existingStudent = await _context.Students.FindAsync(id);
            if (existingStudent == null)
            {
                return NotFound();
            }
            existingStudent.FullName = student.FullName;
            existingStudent.Age = student.Age;
            existingStudent.Email = student.Email;
            existingStudent.GroupId = student.GroupId;
            _context.Students.Update(existingStudent);
            await _context.SaveChangesAsync();
            return NoContent();
        }
     }
}

//API Task: Student Management API
//ASP.NET Core Web API istifadə edərək Student Management API hazırlayın.
//Bu API-də tələbələr və qruplar idarə olunmalıdır. Hər tələbə bir qrupa aid olacaq.
//Tapşırıq
//Layihədə aşağıdakı modellər olmalıdır:
//Student
//Student modelində bu məlumatlar saxlanmalıdır:
//Id, FullName, Age, Email, GroupId
//Group
//Group modelində bu məlumatlar saxlanmalıdır:
//Id, Name
//Student üçün API endpoint-lər
//Bütün tələbələri gətirmək üçün endpoint yazın.
//Id-yə görə bir tələbəni gətirmək üçün endpoint yazın.
//Yeni tələbə əlavə etmək üçün endpoint yazın.
//Mövcud tələbəni yeniləmək üçün endpoint yazın.
//Tələbəni silmək üçün endpoint yazın.
//Group üçün API endpoint-lər
//Bütün qrupları gətirmək üçün endpoint yazın.
//Id-yə görə bir qrupu gətirmək üçün endpoint yazın.
//Yeni qrup əlavə etmək üçün endpoint yazın.
//Mövcud qrupu yeniləmək üçün endpoint yazın.
//Qrupu silmək üçün endpoint yazın.
//DTO tələbləri
//Layihədə DTO-lardan istifadə edin.
//Aşağıdakı DTO-ları yaradın:
//CreateStudentDto
//UpdateStudentDto
//StudentGetDto
//CreateGroupDto
//UpdateGroupDto
//GroupGetDto
//Validation qaydaları
//Student əlavə edilərkən və yenilənərkən aşağıdakı qaydalar yoxlanmalıdır:
//FullName boş ola bilməz.
//FullName minimum 3 simvol olmalıdır.
//Age 16 və 60 arasında olmalıdır.
//Email boş ola bilməz.
//Email düzgün formatda olmalıdır.
//GroupId mövcud olan qrupa aid olmalıdır.
//Eyni email ilə ikinci tələbə yaradıla bilməz.
//Group əlavə edilərkən və yenilənərkən aşağıdakı qaydalar yoxlanmalıdır:
//Name boş ola bilməz.
//Name unikal olmalıdır.
//Service Layer
//Controller-lərdə birbaşa DbContext istifadə etməyin.
//Student əməliyyatları üçün StudentService yazın.
//Group əməliyyatları üçün GroupService yazın.
//Service-lər bütün əsas biznes məntiqini idarə etməlidir.
//Repository Layer
//Database əməliyyatları üçün Repository istifadə edin.
//Student üçün StudentRepository yaradın.
//Group üçün GroupRepository yaradın.
//Repository-lər database ilə işləməlidir.
//Service-lər isə repository-lərdən istifadə etməlidir.
//Axtarış funksiyası
//Student siyahısında axtarış funksiyası olmalıdır.
//İstifadəçi tələbənin adı və ya email-i ilə axtarış edə bilməlidir.
//Məsələn, search dəyəri “ali” olarsa, adı və ya email-i içində “ali” olan tələbələr gəlməlidir.
//Pagination
//Student siyahısında pagination olmalıdır.
//İstifadəçi page və pageSize göndərə bilməlidir.
//Məsələn:
//page = 1
//pageSize = 5
//Bu halda birinci səhifədə 5 tələbə göstərilməlidir.

