using System.ComponentModel.DataAnnotations;

namespace ClientContractManager.Api.DTOs
{
    public class UpdateContractStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}