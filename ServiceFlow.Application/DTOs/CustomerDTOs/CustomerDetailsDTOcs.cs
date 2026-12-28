using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceFlow.Application.DTOs.CustomerDTOs
{
    public class CustomerDetailsDTO
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string? Email { get; set; }
        public string City { get; set; } = null!;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool HasAccount { get; set; }
        public string? Username { get; set; }
        public bool? IsAccountActive { get; set; }
        public int TotalServiceRequests { get; set; }
        public int PendingServiceRequests { get; set; }
        public int CompletedServiceRequests { get; set; }
    }
}
