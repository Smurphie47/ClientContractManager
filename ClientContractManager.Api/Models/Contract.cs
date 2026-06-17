using System.ComponentModel.DataAnnotations;

namespace ClientContractManager.Api.Models
{
    public class Contract
    {
        public int ContractId { get; set; }

        [Required]
        [Display(Name = "Client")]
        public int ClientId { get; set; }

        public Client? Client { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;

        [Display(Name = "Service Level")]
        public string ServiceLevel { get; set; } = string.Empty;

        [Display(Name = "Signed Agreement File")]
        public string? SignedAgreementFileName { get; set; }

        public ICollection<ServiceRequest>? ServiceRequests { get; set; }
    }
}