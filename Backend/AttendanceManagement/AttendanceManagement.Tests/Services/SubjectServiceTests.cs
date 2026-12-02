using AttendanceManagement.API.DTOs;
using AttendanceManagement.API.Models;
using AttendanceManagement.API.Repositories.Interface;
using AttendanceManagement.API.Services.Implementation;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace AttendanceManagement.Tests.Services;

public class SubjectServiceTests
{
    [Fact]
    public async Task GetAllAsync_MapsSubjectsAndDepartmentNames()
    {
        var subjects = new Mock<ISubjectRepository>();
        subjects.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Subject>
        {
            new()
            {
                SubjectId = 1,
                SubjectName = "Algorithms",
                SubjectCode = "CS101",
                DepartmentId = 7,
                Department = new Department { DepartmentId = 7, DepartmentName = "Computer Science" }
            }
        });
        var service = new SubjectService(subjects.Object, new Mock<IDepartmentRepository>().Object);

        var result = await service.GetAllAsync();

        var subject = Assert.Single(result);
        Assert.Equal(1, subject.SubjectId);
        Assert.Equal("Algorithms", subject.SubjectName);
        Assert.Equal("CS101", subject.SubjectCode);
        Assert.Equal(7, subject.DepartmentId);
        Assert.Equal("Computer Science", subject.DepartmentName);
    }

    [Fact]
    public async Task GetByIdAsync_WhenSubjectDoesNotExist_ReturnsNull()
    {
        var subjects = new Mock<ISubjectRepository>();
        subjects.Setup(r => r.GetByIdAsync(42)).ReturnsAsync((Subject?)null);
        var service = new SubjectService(subjects.Object, new Mock<IDepartmentRepository>().Object);

        var result = await service.GetByIdAsync(42);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_WhenDepartmentDoesNotExist_ThrowsAndDoesNotSave()
    {
        var subjects = new Mock<ISubjectRepository>();
        var departments = new Mock<IDepartmentRepository>();
        departments.Setup(r => r.GetByIdAsync(7)).ReturnsAsync((Department?)null);
        var service = new SubjectService(subjects.Object, departments.Object);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(new CreateSubjectDto
            {
                SubjectName = "Algorithms",
                SubjectCode = "CS101",
                DepartmentId = 7
            }));

        Assert.Equal("Department not found.", exception.Message);
        subjects.Verify(r => r.AddAsync(It.IsAny<Subject>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenCodeAlreadyExists_ThrowsConflictError()
    {
        var subjects = new Mock<ISubjectRepository>();
        var departments = new Mock<IDepartmentRepository>();
        departments.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new Department { DepartmentId = 7 });
        subjects.Setup(r => r.ExistsByCodeAsync("CS101", null)).ReturnsAsync(true);
        var service = new SubjectService(subjects.Object, departments.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(new CreateSubjectDto
            {
                SubjectName = "Algorithms",
                SubjectCode = " CS101 ",
                DepartmentId = 7
            }));

        Assert.Equal("Subject code 'CS101' already exists.", exception.Message);
        subjects.Verify(r => r.AddAsync(It.IsAny<Subject>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenValid_TrimsValuesAndReturnsDto()
    {
        var subjects = new Mock<ISubjectRepository>();
        var departments = new Mock<IDepartmentRepository>();
        departments.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(
            new Department { DepartmentId = 7, DepartmentName = "Computer Science" });
        subjects.Setup(r => r.ExistsByCodeAsync("CS101", null)).ReturnsAsync(false);
        subjects.Setup(r => r.AddAsync(It.IsAny<Subject>())).ReturnsAsync((Subject subject) =>
        {
            subject.SubjectId = 3;
            return subject;
        });
        var service = new SubjectService(subjects.Object, departments.Object);

        var result = await service.CreateAsync(new CreateSubjectDto
        {
            SubjectName = "  Algorithms  ",
            SubjectCode = "  CS101  ",
            DepartmentId = 7
        });

        Assert.Equal(3, result.SubjectId);
        Assert.Equal("Algorithms", result.SubjectName);
        Assert.Equal("CS101", result.SubjectCode);
        Assert.Equal("Computer Science", result.DepartmentName);
        subjects.Verify(r => r.AddAsync(It.Is<Subject>(s =>
            s.SubjectName == "Algorithms" && s.SubjectCode == "CS101" && s.DepartmentId == 7)), Times.Once);
    }

    [Theory]
    [InlineData("Subject name is required.", "  ", "CS101")]
    [InlineData("Subject code is required.", "Algorithms", "  ")]
    public async Task CreateAsync_WhenRequiredValueIsBlank_ThrowsWithoutSaving(
        string expectedMessage,
        string name,
        string code)
    {
        var subjects = new Mock<ISubjectRepository>();
        var departments = new Mock<IDepartmentRepository>();
        departments.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new Department { DepartmentId = 7 });
        var service = new SubjectService(subjects.Object, departments.Object);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(new CreateSubjectDto
            {
                SubjectName = name,
                SubjectCode = code,
                DepartmentId = 7
            }));

        Assert.Equal(expectedMessage, exception.Message);
        subjects.Verify(r => r.AddAsync(It.IsAny<Subject>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenSubjectDoesNotExist_ReturnsNull()
    {
        var subjects = new Mock<ISubjectRepository>();
        subjects.Setup(r => r.GetByIdAsync(42)).ReturnsAsync((Subject?)null);
        var departments = new Mock<IDepartmentRepository>();
        var service = new SubjectService(subjects.Object, departments.Object);

        var result = await service.UpdateAsync(42, new UpdateSubjectDto { DepartmentId = 7 });

        Assert.Null(result);
        departments.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenCodeBelongsToAnotherSubject_ThrowsConflictError()
    {
        var subjects = new Mock<ISubjectRepository>();
        var departments = new Mock<IDepartmentRepository>();
        subjects.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Subject { SubjectId = 1 });
        departments.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new Department { DepartmentId = 7 });
        subjects.Setup(r => r.ExistsByCodeAsync("CS101", 1)).ReturnsAsync(true);
        var service = new SubjectService(subjects.Object, departments.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.UpdateAsync(1, new UpdateSubjectDto
            {
                SubjectName = "Algorithms",
                SubjectCode = "CS101",
                DepartmentId = 7
            }));

        Assert.Equal("Subject code 'CS101' already exists.", exception.Message);
        subjects.Verify(r => r.UpdateAsync(It.IsAny<Subject>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenSubjectExists_UpdatesAndReturnsDto()
    {
        var existingSubject = new Subject { SubjectId = 1, SubjectName = "Old", SubjectCode = "OLD" };
        var subjects = new Mock<ISubjectRepository>();
        var departments = new Mock<IDepartmentRepository>();
        subjects.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingSubject);
        departments.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(
            new Department { DepartmentId = 7, DepartmentName = "Science" });
        subjects.Setup(r => r.ExistsByCodeAsync("CS102", 1)).ReturnsAsync(false);
        subjects.Setup(r => r.UpdateAsync(It.IsAny<Subject>())).Returns(Task.CompletedTask);
        var service = new SubjectService(subjects.Object, departments.Object);

        var result = await service.UpdateAsync(1, new UpdateSubjectDto
        {
            SubjectName = "  Data Structures ",
            SubjectCode = " CS102 ",
            DepartmentId = 7
        });

        Assert.NotNull(result);
        Assert.Equal(1, result.SubjectId);
        Assert.Equal("Data Structures", result.SubjectName);
        Assert.Equal("CS102", result.SubjectCode);
        Assert.Equal(7, result.DepartmentId);
        Assert.Equal("Science", result.DepartmentName);
        subjects.Verify(r => r.UpdateAsync(It.Is<Subject>(s =>
            ReferenceEquals(s, existingSubject) &&
            s.SubjectName == "Data Structures" &&
            s.SubjectCode == "CS102" &&
            s.DepartmentId == 7)), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenSubjectDoesNotExist_ReturnsFalse()
    {
        var subjects = new Mock<ISubjectRepository>();
        subjects.Setup(r => r.GetByIdAsync(42)).ReturnsAsync((Subject?)null);
        var service = new SubjectService(subjects.Object, new Mock<IDepartmentRepository>().Object);

        var result = await service.DeleteAsync(42);

        Assert.False(result);
        subjects.Verify(r => r.DeleteAsync(It.IsAny<Subject>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WhenSubjectExists_DeletesAndReturnsTrue()
    {
        var subject = new Subject { SubjectId = 1 };
        var subjects = new Mock<ISubjectRepository>();
        subjects.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(subject);
        subjects.Setup(r => r.DeleteAsync(subject)).Returns(Task.CompletedTask);
        var service = new SubjectService(subjects.Object, new Mock<IDepartmentRepository>().Object);

        var result = await service.DeleteAsync(1);

        Assert.True(result);
        subjects.Verify(r => r.DeleteAsync(subject), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenAttendancePreventsDeletion_ThrowsHelpfulError()
    {
        var subject = new Subject { SubjectId = 1 };
        var subjects = new Mock<ISubjectRepository>();
        subjects.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(subject);
        subjects.Setup(r => r.DeleteAsync(subject)).ThrowsAsync(new DbUpdateException("Foreign key constraint."));
        var service = new SubjectService(subjects.Object, new Mock<IDepartmentRepository>().Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeleteAsync(1));

        Assert.Equal("Cannot delete subject because attendance records exist for this subject.", exception.Message);
    }
}
