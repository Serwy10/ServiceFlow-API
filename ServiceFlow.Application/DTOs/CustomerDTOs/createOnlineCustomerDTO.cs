using System.ComponentModel.DataAnnotations;

namespace ServiceFlow.Application.DTOs.CustomerDTOs
{
    public class createOnlineCustomerDTO
    {

        [Required]
        public string firstName { get; set; } = null!;
        [Required]
        public string lastname { get; set; } = null!;

        [Required]
        public string phoneNumber { get; set; } = null!;

        [EmailAddress]
        [MaxLength(254)]
        public string? email { get; set; }
        public DateTime createdAt { get; set; }
        [Required]
        public string userName { get; set; } = null!;

        [Required]
        public string password { get; set; } = null!;

        [Required]
        public string city { get; set; } = null!;
    }
}
