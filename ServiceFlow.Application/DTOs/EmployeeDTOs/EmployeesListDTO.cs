namespace ServiceFlow.Application.DTOs.EmployeeDTOs
{
    public class EmployeesListDTO
    {
        public List<EmployeeDTO> Employees { get; set; } = new();

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }

        public int TotalPages { get; set; }
    }
}