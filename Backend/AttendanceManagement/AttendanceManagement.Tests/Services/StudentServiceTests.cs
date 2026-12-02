using AttendanceManagement.API.DTOs;
using AttendanceManagement.API.Models;
using AttendanceManagement.API.Repositories.Interface;
using AttendanceManagement.API.Services.Implementation;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace AttendanceManagement.Tests.Services;

public class StudentServiceTests
{
    [Fact]
    public async Task GetAllAsync_MapsStudentsAndDepartmentNames()
    {
        var students = new Mock<IStudentRepository>();
        students.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Student>
        {
            new()
            {
                StudentId = 1,
                StudentName = "Alice",
                Email = "alice@example.com",
                Phone = "123",
                DepartmentId = 7,
                Department = new Department { DepartmentId = 7, DepartmentName = "Computer Science" }
            }
        });
        var service = new StudentService(students.Object, new Mock<IDepartmentRepository>().Object);

        var result = await service.GetAllAsync();

        var student = Assert.Single(result);
        Assert.Equal(1, student.StudentId);
        Assert.Equal("Alice", student.StudentName);
        Assert.Equal("alice@example.com", student.Email);
        Assert.Equal("123", student.Phone);
        Assert.Equal(7, student.DepartmentId);
        Assert.Equal("Computer Science", student.DepartmentName);
    }

    [Fact]
    public async Task GetByIdAsync_WhenStudentDoesNotExist_ReturnsNull()
    {
        var students = new Mock<IStudentRepository>();
        students.Setup(r => r.GetByIdAsync(42)).ReturnsAsync((Student?)null);
        var service = new StudentService(students.Object, new Mock<IDepartmentRepository>().Object);

        var result = await service.GetByIdAsync(42);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_WhenDepartmentDoesNotExist_ThrowsAndDoesNotSave()
    {
        var students = new Mock<IStudentRepository>();
        var departments = new Mock<IDepartmentRepository>();
        departments.Setup(r => r.GetByIdAsync(7)).ReturnsAsync((Department?)null);
        var service = new StudentService(students.Object, departments.Object);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(new CreateStudentDto
            {
                StudentName = "Alice",
                Email = "alice@example.com",
                DepartmentId = 7
            }));

        Assert.Equal("Department not found.", exception.Message);
        students.Verify(r => r.AddAsync(It.IsAny<Student>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_TrimsValuesAndReturnsDepartmentName()
    {
        var students = new Mock<IStudentRepository>();
        var departments = new Mock<IDepartmentRepository>();
        departments.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(
            new Department { DepartmentId = 7, DepartmentName = "Computer Science" });
        students.Setup(r => r.AddAsync(It.IsAny<Student>())).ReturnsAsync((Student student) =>
        {
            student.StudentId = 5;
            return student;
        });
        var service = new StudentService(students.Object, departments.Object);

        var result = await service.CreateAsync(new CreateStudentDto
        {
            StudentName = "  Alice Smith  ",
            Email = "  alice@example.com  ",
            Phone = "  555-0100  ",
            DepartmentId = 7
        });

        Assert.Equal(5, result.StudentId);
        Assert.Equal("Alice Smith", result.StudentName);
        Assert.Equal("alice@example.com", result.Email);
        Assert.Equal("555-0100", result.Phone);
        Assert.Equal(7, result.DepartmentId);
        Assert.Equal("Computer Science", result.DepartmentName);
        students.Verify(r => r.AddAsync(It.Is<Student>(s =>
            s.StudentName == "Alice Smith" &&
            s.Email == "alice@example.com" &&
            s.Phone == "555-0100" &&
            s.DepartmentId == 7)), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenPhoneIsBlank_SavesNullPhone()
    {
        var students = new Mock<IStudentRepository>();
        var departments = new Mock<IDepartmentRepository>();
        departments.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new Department
        {
            DepartmentId = 7,
            DepartmentName = "Science"
        });
        students.Setup(r => r.AddAsync(It.IsAny<Student>())).ReturnsAsync((Student student) => student);
        var service = new StudentService(students.Object, departments.Object);

        var result = await service.CreateAsync(new CreateStudentDto
        {
            StudentName = "Alice",
            Email = "alice@example.com",
            Phone = "  ",
            DepartmentId = 7
        });

        Assert.Null(result.Phone);
        students.Verify(r => r.AddAsync(It.Is<Student>(s => s.Phone == null)), Times.Once);
    }

    [Theory]
    [InlineData("Student name is required.", "   ", "alice@example.com")]
    [InlineData("Email is required.", "Alice", "  ")]
    public async Task CreateAsync_WhenRequiredValueIsBlank_ThrowsWithoutSaving(
        string expectedMessage,
        string name,
        string email)
    {
        var students = new Mock<IStudentRepository>();
        var departments = new Mock<IDepartmentRepository>();
        departments.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new Department { DepartmentId = 7 });
        var service = new StudentService(students.Object, departments.Object);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(new CreateStudentDto
            {
                StudentName = name,
                Email = email,
                DepartmentId = 7
            }));

        Assert.Equal(expectedMessage, exception.Message);
        students.Verify(r => r.AddAsync(It.IsAny<Student>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenStudentDoesNotExist_ReturnsNull()
    {
        var students = new Mock<IStudentRepository>();
        var departments = new Mock<IDepartmentRepository>();
        students.Setup(r => r.GetByIdAsync(42)).ReturnsAsync((Student?)null);
        var service = new StudentService(students.Object, departments.Object);

        var result = await service.UpdateAsync(42, new UpdateStudentDto { DepartmentId = 7 });

        Assert.Null(result);
        departments.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenDepartmentDoesNotExist_ThrowsAndDoesNotUpdate()
    {
        var students = new Mock<IStudentRepository>();
        var departments = new Mock<IDepartmentRepository>();
        students.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Student { StudentId = 1 });
        departments.Setup(r => r.GetByIdAsync(7)).ReturnsAsync((Department?)null);
        var service = new StudentService(students.Object, departments.Object);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.UpdateAsync(1, new UpdateStudentDto
            {
                StudentName = "Alice",
                Email = "alice@example.com",
                DepartmentId = 7
            }));

        Assert.Equal("Department not found.", exception.Message);
        students.Verify(r => r.UpdateAsync(It.IsAny<Student>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenStudentExists_UpdatesStudent()
    {
        var existingStudent = new Student { StudentId = 1, StudentName = "Old", DepartmentId = 2 };
        var students = new Mock<IStudentRepository>();
        var departments = new Mock<IDepartmentRepository>();
        students.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingStudent);
        departments.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(
            new Department { DepartmentId = 7, DepartmentName = "Science" });
        students.Setup(r => r.UpdateAsync(It.IsAny<Student>())).Returns(Task.CompletedTask);
        var service = new StudentService(students.Object, departments.Object);

        var result = await service.UpdateAsync(1, new UpdateStudentDto
        {
            StudentName = "  Alice  ",
            Email = "  alice@example.com ",
            Phone = "  ",
            DepartmentId = 7
        });

        Assert.NotNull(result);
        Assert.Equal(1, result.StudentId);
        Assert.Equal("Alice", result.StudentName);
        Assert.Equal("alice@example.com", result.Email);
        Assert.Null(result.Phone);
        Assert.Equal(7, result.DepartmentId);
        Assert.Equal("Science", result.DepartmentName);
        students.Verify(r => r.UpdateAsync(It.Is<Student>(s =>
            ReferenceEquals(s, existingStudent) &&
            s.StudentName == "Alice" &&
            s.Email == "alice@example.com" &&
            s.Phone == null &&
            s.DepartmentId == 7)), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenStudentDoesNotExist_ReturnsFalse()
    {
        var students = new Mock<IStudentRepository>();
        students.Setup(r => r.GetByIdAsync(42)).ReturnsAsync((Student?)null);
        var service = new StudentService(students.Object, new Mock<IDepartmentRepository>().Object);

        var result = await service.DeleteAsync(42);

        Assert.False(result);
        students.Verify(r => r.DeleteAsync(It.IsAny<Student>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WhenStudentExists_DeletesAndReturnsTrue()
    {
        var student = new Student { StudentId = 1 };
        var students = new Mock<IStudentRepository>();
        students.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(student);
        students.Setup(r => r.DeleteAsync(student)).Returns(Task.CompletedTask);
        var service = new StudentService(students.Object, new Mock<IDepartmentRepository>().Object);

        var result = await service.DeleteAsync(1);

        Assert.True(result);
        students.Verify(r => r.DeleteAsync(student), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenAttendancePreventsDeletion_ThrowsHelpfulError()
    {
        var student = new Student { StudentId = 1 };
        var students = new Mock<IStudentRepository>();
        students.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(student);
        students.Setup(r => r.DeleteAsync(student)).ThrowsAsync(new DbUpdateException("Foreign key constraint."));
        var service = new StudentService(students.Object, new Mock<IDepartmentRepository>().Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeleteAsync(1));

        Assert.Equal("Cannot delete student because attendance records exist for this student.", exception.Message);
    }
}
