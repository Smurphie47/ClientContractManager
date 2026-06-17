using System.ComponentModel.DataAnnotations;

namespace ClientContractManager.DTOs
{
    public class UpdateContractStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}