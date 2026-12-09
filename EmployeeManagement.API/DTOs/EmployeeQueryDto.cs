namespace EmployeeManagement.API.DTOs;

public class EmployeeQueryDto
{
    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public string? Search { get; set; }

    public string SortBy { get; set; } = "id";

    public string SortDirection { get; set; } = "asc";
}