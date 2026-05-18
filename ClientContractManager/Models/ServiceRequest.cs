using System.ComponentModel.DataAnnotations;

namespace ClientContractManager.Models
{
    public class ServiceRequest
    {
        public int ServiceRequestId { get; set; }

        [Required]
        [Display(Name = "Contract")]
        public int ContractId { get; set; }

        public Contract? Contract { get; set; }

        [Required]
        public string Description { get; set; }

        [DataType(DataType.Currency)]
        public decimal Cost { get; set; }

        [Required]
        public string Status { get; set; }
    }
}