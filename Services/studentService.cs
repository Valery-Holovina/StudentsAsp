using Microsoft.EntityFrameworkCore;

public interface IStudentService
{
    Task<IEnumerable<Student>> GetStudentsAsync();
    Task<Student?> GetStudentByIdAsync(int id);
    Task<Student> CreateStudentAsync(Student student);
    Task<Student?> UpdateStudentAsync(int id, Student student);
    Task<Student?> DeleteStudentAsync(int id);
}

public class StudentService: IStudentService
{
    private readonly StudentContext _context;

    public StudentService(StudentContext context)
    {
        _context = context;
    }


    public async Task<IEnumerable<Student>> GetStudentsAsync()
    {
        return await _context.Students.ToListAsync();
    }


    public async Task<Student> GetStudentByIdAsync(int id)
    {
        return await _context.Students.FirstOrDefaultAsync(x => x.Id == id);
    }


    public async Task<Student> CreateStudentAsync(Student student)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return student;
    }

    public async Task<Student> UpdateStudentAsync(int id, Student student)
    {
        var all = await _context.Students.FirstOrDefaultAsync(x => x.Id == id);

        if (all == null)
        {
            return null;
        }
        else
        {
              all.Name = student.Name;
              all.Email = student.Email;
        }

        await _context.SaveChangesAsync();
        return all;

      
    }

    public async Task<Student> DeleteStudentAsync(int id)
    {

        var s = await _context.Students.FirstOrDefaultAsync(x => x.Id == id);

        if (s == null)
        {
            return null;
        }
        else
        {
        var del =  _context.Students.Remove(s);

        }
       _context.SaveChangesAsync();
        return s;
    }
}