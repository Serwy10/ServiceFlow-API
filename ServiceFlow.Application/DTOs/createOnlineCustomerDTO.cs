using System.ComponentModel.DataAnnotations;

namespace ServiceFlow.API.DTOs
{
    public class createOnlineCustomerDTO
    {

        [Required]
        public string firstName { get; set; } = null!;
        [Required]
        public string lastname { get; set; } = null!;

        [Required]
        public string phoneNumber { get; set; } = null!;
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
