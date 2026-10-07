using CampusDocs.Api.Models;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CampusDocs.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateStudent(
            Student student,
            [FromServices] IValidator<Student> validator)
        {
            var validationResult = await validator.ValidateAsync(student);

            if (!validationResult.IsValid)
            {
                AddErrorsToModelState(validationResult);
                return ValidationProblem(ModelState);
            }

            Student newStudent = new Student
            {
                Age = student.Age,
                Email = student.Email,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Status = student.Status,
                StudentCode = student.StudentCode,
                UserName = student.UserName
            };

            SourceStudents.Add(newStudent);

            return Ok("Student created successfully.");
        }

        [HttpPut("{studentCode}")]
        public async Task<IActionResult> UpdateStudent(
            string studentCode,
            [FromBody] UpdateStudentRequest request,
            [FromServices] IValidator<UpdateStudentRequest> validator)
        {
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                AddErrorsToModelState(validationResult);
                return ValidationProblem(ModelState);
            }

            var student = SourceStudents.FirstOrDefault(s => s.StudentCode == studentCode);

            if (student == null)
            {
                return NotFound($"'{studentCode}' kodlu tələbə tapılmadı.");
            }

            if (request.FirstName != null)
                student.FirstName = request.FirstName;
            if (request.LastName != null)
                student.LastName = request.LastName;
            student.Age = request.Age;
            if (request.Email != null)
                student.Email = request.Email;
            if (request.Status != null)
                student.Status = request.Status;

            return Ok(student);
        }

        private void AddErrorsToModelState(FluentValidation.Results.ValidationResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
        }

        public static List<Student> SourceStudents = new List<Student>();
    }
}
