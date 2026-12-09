using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Models;
using EmployeeManagement.API.Repositories;

namespace EmployeeManagement.API.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Employee>> GetAllAsync()
    {
        return _repository.GetAllAsync();
    }

    public Task<Employee?> GetByIdAsync(int id)
    {
        return _repository.GetByIdAsync(id);
    }

    public async Task<Employee> CreateAsync(CreateEmployeeDto dto)
    {
        if (await _repository.EmailExistsAsync(dto.Email))
        {
            throw new InvalidOperationException(
                "Email already exists.");
        }

        var employee = new Employee
        {
            Name = dto.Name,
            Email = dto.Email,
            Department = dto.Department,
            Salary = dto.Salary,
            CreatedDate = DateTime.UtcNow
        };

        return await _repository.AddAsync(employee);
    }

    public async Task<bool> UpdateAsync(
        int id,
        UpdateEmployeeDto dto)
    {
        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
            return false;

        if (await _repository.EmailExistsAsync(dto.Email, id))
        {
            throw new InvalidOperationException(
                "Email already exists.");
        }

        employee.Name = dto.Name;
        employee.Email = dto.Email;
        employee.Department = dto.Department;
        employee.Salary = dto.Salary;
        //employee.CreatedDate = DateTime.UtcNow;

        await _repository.UpdateAsync(employee);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
            return false;

        await _repository.DeleteAsync(employee);

        return true;
    }
    public Task<PagedResultDto<Employee>> GetPagedAsync(
    EmployeeQueryDto query)
    {
        query.PageNumber = Math.Max(1, query.PageNumber);
        query.PageSize = Math.Clamp(query.PageSize, 1, 100);

        return _repository.GetPagedAsync(query);
    }
}