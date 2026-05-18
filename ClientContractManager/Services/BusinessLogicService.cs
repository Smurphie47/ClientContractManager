using System;
using System.IO;

namespace ClientContractManager.Services
{
    public class BusinessLogicService
    {
        public decimal CalculateZarAmount(decimal usdAmount, decimal exchangeRate)
        {
            if (usdAmount <= 0)
            {
                throw new ArgumentException("USD amount must be greater than zero.");
            }

            if (exchangeRate <= 0)
            {
                throw new ArgumentException("Exchange rate must be greater than zero.");
            }

            return Math.Round(usdAmount * exchangeRate, 2);
        }

        public bool IsValidPdfFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return false;
            }

            string extension = Path.GetExtension(fileName);

            return extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase);
        }

        public void ValidatePdfFile(string fileName)
        {
            if (!IsValidPdfFile(fileName))
            {
                throw new ArgumentException("Only PDF files are allowed.");
            }
        }

        public bool CanCreateServiceRequest(string contractStatus)
        {
            if (string.IsNullOrWhiteSpace(contractStatus))
            {
                return false;
            }

            if (contractStatus.Equals("Expired", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (contractStatus.Equals("On Hold", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return true;
        }
    }
}