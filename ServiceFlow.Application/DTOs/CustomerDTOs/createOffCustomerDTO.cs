using System.ComponentModel.DataAnnotations;

namespace ServiceFlow.Application.DTOs.CustomerDTOs
{
    public class createOffCustomerDTO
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

        [Required]
        public string city { get; set; } = null!;
        public DateTime createdAt { get; set; }


    }
}
