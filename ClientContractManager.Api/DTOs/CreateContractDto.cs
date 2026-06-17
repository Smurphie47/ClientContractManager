using System.ComponentModel.DataAnnotations;

namespace ClientContractManager.Api.DTOs
{
    public class CreateContractDto
    {
        [Required]
        public int ClientId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;

        [Required]
        public string ServiceLevel { get; set; } = string.Empty;

        public string? SignedAgreementFileName { get; set; }
    }
}
