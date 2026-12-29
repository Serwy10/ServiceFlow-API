namespace ServiceFlow.Application.DTOs.EmployeeDTOs
{
    public class EmployeeDTO
    {
        public int EmployeeId { get; set; }

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;

        public string? Email { get; set; }

        public string City { get; set; } = null!;

        public string Username { get; set; } = null!;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public int TotalAssignedAppointments { get; set; }
    }
}