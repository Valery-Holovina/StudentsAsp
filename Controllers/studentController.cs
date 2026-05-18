using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class StudentController : ControllerBase
{
    private readonly IStudentService _service;

    public StudentController(IStudentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetStudents()
    {
        var students = await _service.GetStudentsAsync();
        return Ok(students);

    }


    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var students = await _service.GetStudentByIdAsync(id);
        return Ok(students);
    }

     [HttpPost]
    public async Task<IActionResult> Create([FromBody] Student s)
    {
        return Ok(await _service.CreateStudentAsync(s));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id,[FromBody] Student s)
    {
        var updated = await _service.UpdateStudentAsync(id, s);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var del = await _service.DeleteStudentAsync(id);
        return Ok(del);
    }
}