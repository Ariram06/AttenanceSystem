using AttendanceManagement.API.DTOs;
using AttendanceManagement.API.Models;
using AttendanceManagement.API.Repositories.Interface;
using AttendanceManagement.API.Services.Implementation;
using Moq;

namespace AttendanceManagement.Tests.Services;

public class AttendanceServiceTests
{
    [Fact]
    public async Task GetAllAsync_MapsAttendanceAndRelatedNames()
    {
        var attendance = new Mock<IAttendanceRepository>();
        attendance.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Attendance>
        {
            new()
            {
                AttendanceId = 1,
                StudentId = 2,
                Student = new Student { StudentId = 2, StudentName = "Alice" },
                SubjectId = 3,
                Subject = new Subject { SubjectId = 3, SubjectName = "Algorithms" },
                AttendanceDate = new DateTime(2026, 12, 1),
                Status = "Present"
            }
        });
        var service = new AttendanceService(
            attendance.Object,
            new Mock<IStudentRepository>().Object,
            new Mock<ISubjectRepository>().Object);

        var result = await service.GetAllAsync();

        var record = Assert.Single(result);
        Assert.Equal(1, record.AttendanceId);
        Assert.Equal(2, record.StudentId);
        Assert.Equal("Alice", record.StudentName);
        Assert.Equal(3, record.SubjectId);
        Assert.Equal("Algorithms", record.SubjectName);
        Assert.Equal(new DateTime(2026, 12, 1), record.AttendanceDate);
        Assert.Equal("Present", record.Status);
    }

    [Fact]
    public async Task GetByIdAsync_WhenRecordDoesNotExist_ReturnsNull()
    {
        var attendance = new Mock<IAttendanceRepository>();
        attendance.Setup(r => r.GetByIdAsync(42)).ReturnsAsync((Attendance?)null);
        var service = new AttendanceService(
            attendance.Object,
            new Mock<IStudentRepository>().Object,
            new Mock<ISubjectRepository>().Object);

        var result = await service.GetByIdAsync(42);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_WhenDateIsMissing_ThrowsAndDoesNotSave()
    {
        var attendance = new Mock<IAttendanceRepository>();
        var service = CreateService(attendance);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(new CreateAttendanceDto
            {
                StudentId = 1,
                SubjectId = 2,
                Status = "Present"
            }));

        Assert.Equal("Attendance date is required.", exception.Message);
        attendance.Verify(r => r.AddAsync(It.IsAny<Attendance>()), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Late")]
    [InlineData("present")]
    public async Task CreateAsync_WhenStatusIsNotAllowed_ThrowsAndDoesNotSave(string status)
    {
        var attendance = new Mock<IAttendanceRepository>();
        var service = CreateService(attendance);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(new CreateAttendanceDto
            {
                StudentId = 1,
                SubjectId = 2,
                AttendanceDate = new DateTime(2026, 12, 1),
                Status = status
            }));

        Assert.Equal("Status must be either Present or Absent.", exception.Message);
        attendance.Verify(r => r.AddAsync(It.IsAny<Attendance>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenStudentDoesNotExist_ThrowsAndDoesNotCheckSubject()
    {
        var attendance = new Mock<IAttendanceRepository>();
        var students = new Mock<IStudentRepository>();
        var subjects = new Mock<ISubjectRepository>();
        students.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Student?)null);
        var service = new AttendanceService(attendance.Object, students.Object, subjects.Object);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(ValidCreateDto()));

        Assert.Equal("Student not found.", exception.Message);
        subjects.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
        attendance.Verify(r => r.AddAsync(It.IsAny<Attendance>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenSubjectDoesNotExist_ThrowsAndDoesNotCheckDuplicate()
    {
        var attendance = new Mock<IAttendanceRepository>();
        var students = new Mock<IStudentRepository>();
        var subjects = new Mock<ISubjectRepository>();
        students.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Student { StudentId = 1 });
        subjects.Setup(r => r.GetByIdAsync(2)).ReturnsAsync((Subject?)null);
        var service = new AttendanceService(attendance.Object, students.Object, subjects.Object);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(ValidCreateDto()));

        Assert.Equal("Subject not found.", exception.Message);
        attendance.Verify(r => r.ExistsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>()), Times.Never);
        attendance.Verify(r => r.AddAsync(It.IsAny<Attendance>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenRecordAlreadyExists_ThrowsConflictAndDoesNotSave()
    {
        var attendance = new Mock<IAttendanceRepository>();
        var students = new Mock<IStudentRepository>();
        var subjects = new Mock<ISubjectRepository>();
        students.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Student { StudentId = 1 });
        subjects.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(new Subject { SubjectId = 2 });
        attendance.Setup(r => r.ExistsAsync(1, 2, new DateTime(2026, 12, 1))).ReturnsAsync(true);
        var service = new AttendanceService(attendance.Object, students.Object, subjects.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(ValidCreateDto()));

        Assert.Equal("Attendance already exists for this student, subject and date.", exception.Message);
        attendance.Verify(r => r.AddAsync(It.IsAny<Attendance>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenValid_TrimsStatusAndDropsTimeFromDate()
    {
        var attendance = new Mock<IAttendanceRepository>();
        var students = new Mock<IStudentRepository>();
        var subjects = new Mock<ISubjectRepository>();
        students.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Student { StudentId = 1, StudentName = "Alice" });
        subjects.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(new Subject { SubjectId = 2, SubjectName = "Algorithms" });
        attendance.Setup(r => r.ExistsAsync(1, 2, new DateTime(2026, 12, 1))).ReturnsAsync(false);
        attendance.Setup(r => r.AddAsync(It.IsAny<Attendance>())).ReturnsAsync((Attendance record) =>
        {
            record.AttendanceId = 10;
            return record;
        });
        var service = new AttendanceService(attendance.Object, students.Object, subjects.Object);
        var dateWithTime = new DateTime(2026, 12, 1, 14, 30, 0);

        var result = await service.CreateAsync(new CreateAttendanceDto
        {
            StudentId = 1,
            SubjectId = 2,
            AttendanceDate = dateWithTime,
            Status = " Present "
        });

        Assert.Equal(10, result.AttendanceId);
        Assert.Equal("Alice", result.StudentName);
        Assert.Equal("Algorithms", result.SubjectName);
        Assert.Equal(new DateTime(2026, 12, 1), result.AttendanceDate);
        Assert.Equal("Present", result.Status);
        attendance.Verify(r => r.ExistsAsync(1, 2, new DateTime(2026, 12, 1)), Times.Once);
        attendance.Verify(r => r.AddAsync(It.Is<Attendance>(a =>
            a.StudentId == 1 &&
            a.SubjectId == 2 &&
            a.AttendanceDate == new DateTime(2026, 12, 1) &&
            a.Status == "Present")), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenStatusIsInvalid_ThrowsWithoutLoadingRecord()
    {
        var attendance = new Mock<IAttendanceRepository>();
        var service = CreateService(attendance);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.UpdateAsync(1, new UpdateAttendanceDto { Status = "Late" }));

        Assert.Equal("Status must be either Present or Absent.", exception.Message);
        attendance.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenRecordDoesNotExist_ReturnsNull()
    {
        var attendance = new Mock<IAttendanceRepository>();
        attendance.Setup(r => r.GetByIdAsync(42)).ReturnsAsync((Attendance?)null);
        var service = CreateService(attendance);

        var result = await service.UpdateAsync(42, new UpdateAttendanceDto { Status = "Present" });

        Assert.Null(result);
        attendance.Verify(r => r.UpdateAsync(It.IsAny<Attendance>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenRecordExists_TrimsStatusAndUpdatesRecord()
    {
        var record = new Attendance
        {
            AttendanceId = 1,
            StudentId = 2,
            Student = new Student { StudentName = "Alice" },
            SubjectId = 3,
            Subject = new Subject { SubjectName = "Algorithms" },
            AttendanceDate = new DateTime(2026, 12, 1),
            Status = "Absent"
        };
        var attendance = new Mock<IAttendanceRepository>();
        attendance.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(record);
        attendance.Setup(r => r.UpdateAsync(record)).Returns(Task.CompletedTask);
        var service = CreateService(attendance);

        var result = await service.UpdateAsync(1, new UpdateAttendanceDto { Status = " Present " });

        Assert.NotNull(result);
        Assert.Equal("Present", result.Status);
        Assert.Equal("Alice", result.StudentName);
        Assert.Equal("Algorithms", result.SubjectName);
        Assert.Equal("Present", record.Status);
        attendance.Verify(r => r.UpdateAsync(record), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenRecordDoesNotExist_ReturnsFalse()
    {
        var attendance = new Mock<IAttendanceRepository>();
        attendance.Setup(r => r.GetByIdAsync(42)).ReturnsAsync((Attendance?)null);
        var service = CreateService(attendance);

        var result = await service.DeleteAsync(42);

        Assert.False(result);
        attendance.Verify(r => r.DeleteAsync(It.IsAny<Attendance>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WhenRecordExists_DeletesAndReturnsTrue()
    {
        var record = new Attendance { AttendanceId = 1 };
        var attendance = new Mock<IAttendanceRepository>();
        attendance.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(record);
        attendance.Setup(r => r.DeleteAsync(record)).Returns(Task.CompletedTask);
        var service = CreateService(attendance);

        var result = await service.DeleteAsync(1);

        Assert.True(result);
        attendance.Verify(r => r.DeleteAsync(record), Times.Once);
    }

    private static AttendanceService CreateService(Mock<IAttendanceRepository> attendance) => new(
        attendance.Object,
        new Mock<IStudentRepository>().Object,
        new Mock<ISubjectRepository>().Object);

    private static CreateAttendanceDto ValidCreateDto() => new()
    {
        StudentId = 1,
        SubjectId = 2,
        AttendanceDate = new DateTime(2026, 12, 1),
        Status = "Present"
    };
}
