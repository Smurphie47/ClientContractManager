using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;

namespace ClientContractManager.Models
{
    public class Client
    {
        public int ClientId { get; set; }

        [Required]
        public string Name { get; set; }

        [Display(Name = "Contact Details")]
        public string ContactDetails { get; set; }

        public string Region { get; set; }

        public ICollection<Contract>? Contracts { get; set; }
    }
}