using System.ComponentModel.DataAnnotations;

namespace ClientContractManager.Api.Models
{
    public class Client
    {
        public int ClientId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Contact Details")]
        public string ContactDetails { get; set; } = string.Empty;

        public string Region { get; set; } = string.Empty;

        public ICollection<Contract>? Contracts { get; set; }
    }
}