using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceFlow.Application.DTOs.CustomerDTOs
{

    public class CustomerSummaryDTO
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string? Email { get; set; }
        public string City { get; set; } = null!;
        public bool IsActive { get; set; }
        public bool HasAccount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}