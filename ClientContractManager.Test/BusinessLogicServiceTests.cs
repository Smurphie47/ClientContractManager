using ClientContractManager.Services;
using Xunit;

namespace ClientContractManager.Tests
{
    public class BusinessLogicServiceTests
    {
        [Fact]
        public void CalculateZarAmount_ShouldReturnCorrectAmount_WhenUsdAndRateAreValid()
        {
            // Arrange
            var service = new BusinessLogicService();
            decimal usdAmount = 100m;
            decimal exchangeRate = 18.50m;

            // Act
            decimal result = service.CalculateZarAmount(usdAmount, exchangeRate);

            // Assert
            Assert.Equal(1850.00m, result);
        }

        [Fact]
        public void CalculateZarAmount_ShouldThrowError_WhenUsdAmountIsZero()
        {
            // Arrange
            var service = new BusinessLogicService();

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                service.CalculateZarAmount(0m, 18.50m));
        }

        [Fact]
        public void IsValidPdfFile_ShouldReturnTrue_WhenFileIsPdf()
        {
            // Arrange
            var service = new BusinessLogicService();

            // Act
            bool result = service.IsValidPdfFile("signed-agreement.pdf");

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsValidPdfFile_ShouldReturnFalse_WhenFileIsExe()
        {
            // Arrange
            var service = new BusinessLogicService();

            // Act
            bool result = service.IsValidPdfFile("malware.exe");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void ValidatePdfFile_ShouldThrowError_WhenFileIsRestrictedType()
        {
            // Arrange
            var service = new BusinessLogicService();

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                service.ValidatePdfFile("dangerous-file.exe"));
        }

        [Fact]
        public void CanCreateServiceRequest_ShouldReturnFalse_WhenContractIsExpired()
        {
            // Arrange
            var service = new BusinessLogicService();

            // Act
            bool result = service.CanCreateServiceRequest("Expired");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void CanCreateServiceRequest_ShouldReturnFalse_WhenContractIsOnHold()
        {
            // Arrange
            var service = new BusinessLogicService();

            // Act
            bool result = service.CanCreateServiceRequest("On Hold");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void CanCreateServiceRequest_ShouldReturnTrue_WhenContractIsActive()
        {
            // Arrange
            var service = new BusinessLogicService();

            // Act
            bool result = service.CanCreateServiceRequest("Active");

            // Assert
            Assert.True(result);
        }
    }
}