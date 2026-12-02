using AttendanceManagement.API.DTOs;
using AttendanceManagement.API.Models;
using AttendanceManagement.API.Repositories.Interface;
using AttendanceManagement.API.Services.Implementation;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace AttendanceManagement.Tests.Services;

public class DepartmentServiceTests
{
    [Fact]
    public async Task GetAllAsync_MapsDepartmentsToDtos()
    {
        var repository = new Mock<IDepartmentRepository>();
        repository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Department>
        {
            new() { DepartmentId = 1, DepartmentName = "Computer Science", Description = "CS" }
        });
        var service = new DepartmentService(repository.Object);

        var result = await service.GetAllAsync();

        var department = Assert.Single(result);
        Assert.Equal(1, department.DepartmentId);
        Assert.Equal("Computer Science", department.DepartmentName);
        Assert.Equal("CS", department.Description);
    }

    [Fact]
    public async Task GetByIdAsync_WhenDepartmentExists_ReturnsDto()
    {
        var repository = new Mock<IDepartmentRepository>();
        repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Department
        {
            DepartmentId = 1,
            DepartmentName = "Computer Science",
            Description = "CS"
        });
        var service = new DepartmentService(repository.Object);

        var result = await service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.DepartmentId);
        Assert.Equal("Computer Science", result.DepartmentName);
        Assert.Equal("CS", result.Description);
    }

    [Fact]
    public async Task GetByIdAsync_WhenDepartmentDoesNotExist_ReturnsNull()
    {
        var repository = new Mock<IDepartmentRepository>();
        repository.Setup(r => r.GetByIdAsync(42)).ReturnsAsync((Department?)null);
        var service = new DepartmentService(repository.Object);

        var result = await service.GetByIdAsync(42);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_TrimsValuesAndReturnsCreatedDto()
    {
        var repository = new Mock<IDepartmentRepository>();
        repository.Setup(r => r.AddAsync(It.IsAny<Department>()))
            .ReturnsAsync((Department department) =>
            {
                department.DepartmentId = 2;
                return department;
            });
        var service = new DepartmentService(repository.Object);

        var result = await service.CreateAsync(new CreateDepartmentDto
        {
            DepartmentName = "  Computer Science  ",
            Description = "  CS department  "
        });

        Assert.Equal(2, result.DepartmentId);
        Assert.Equal("Computer Science", result.DepartmentName);
        Assert.Equal("CS department", result.Description);
        repository.Verify(r => r.AddAsync(It.Is<Department>(d =>
            d.DepartmentName == "Computer Science" &&
            d.Description == "CS department")), Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_WhenNameIsBlank_ThrowsAndDoesNotSave(string name)
    {
        var repository = new Mock<IDepartmentRepository>();
        var service = new DepartmentService(repository.Object);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(new CreateDepartmentDto { DepartmentName = name }));

        Assert.Equal("Department name is required.", exception.Message);
        repository.Verify(r => r.AddAsync(It.IsAny<Department>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenDescriptionIsBlank_SavesNullDescription()
    {
        var repository = new Mock<IDepartmentRepository>();
        repository.Setup(r => r.AddAsync(It.IsAny<Department>()))
            .ReturnsAsync((Department department) => department);
        var service = new DepartmentService(repository.Object);

        var result = await service.CreateAsync(new CreateDepartmentDto
        {
            DepartmentName = "Science",
            Description = "  "
        });

        Assert.Null(result.Description);
        repository.Verify(r => r.AddAsync(It.Is<Department>(d => d.Description == null)), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenDepartmentExists_UpdatesAndReturnsDto()
    {
        var repository = new Mock<IDepartmentRepository>();
        repository.Setup(r => r.UpdateAsync(3, It.IsAny<Department>()))
            .ReturnsAsync((int id, Department department) =>
            {
                department.DepartmentId = id;
                return department;
            });
        var service = new DepartmentService(repository.Object);

        var result = await service.UpdateAsync(3, new UpdateDepartmentDto
        {
            DepartmentName = "  Mathematics ",
            Description = "  Math department  "
        });

        Assert.NotNull(result);
        Assert.Equal(3, result.DepartmentId);
        Assert.Equal("Mathematics", result.DepartmentName);
        Assert.Equal("Math department", result.Description);
        repository.Verify(r => r.UpdateAsync(3, It.Is<Department>(d =>
            d.DepartmentName == "Mathematics" && d.Description == "Math department")), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenDepartmentDoesNotExist_ReturnsNull()
    {
        var repository = new Mock<IDepartmentRepository>();
        repository.Setup(r => r.UpdateAsync(42, It.IsAny<Department>()))
            .ReturnsAsync((Department?)null);
        var service = new DepartmentService(repository.Object);

        var result = await service.UpdateAsync(42, new UpdateDepartmentDto
        {
            DepartmentName = "Science"
        });

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsRepositoryResult()
    {
        var repository = new Mock<IDepartmentRepository>();
        repository.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
        var service = new DepartmentService(repository.Object);

        var result = await service.DeleteAsync(1);

        Assert.True(result);
        repository.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenRelatedRecordsPreventDeletion_ThrowsHelpfulError()
    {
        var repository = new Mock<IDepartmentRepository>();
        repository.Setup(r => r.DeleteAsync(1)).ThrowsAsync(new DbUpdateException("Foreign key constraint."));
        var service = new DepartmentService(repository.Object);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeleteAsync(1));

        Assert.Equal("Cannot delete department because students or subjects are assigned to it.", exception.Message);
    }
}
