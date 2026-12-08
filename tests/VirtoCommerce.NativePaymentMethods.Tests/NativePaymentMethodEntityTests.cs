using FluentAssertions;
using VirtoCommerce.NativePaymentMethods.Data.Models;
using Xunit;

namespace VirtoCommerce.NativePaymentMethods.Tests
{
    public class NativePaymentMethodEntityTests
    {
        [Fact]
        public void Patch_ExistingMethod_KeepsStoredCode()
        {
            // Arrange
            var stored = new NativePaymentMethodEntity { Code = "Cash", Name = "Cash", IsEnabled = true };
            var modified = new NativePaymentMethodEntity { Code = "Other", Name = "Cash on delivery", Description = "Pay the courier", IsEnabled = false };

            // Act
            modified.Patch(stored);

            // Assert
            stored.Code.Should().Be("Cash");
            stored.Name.Should().Be("Cash on delivery");
            stored.Description.Should().Be("Pay the courier");
            stored.IsEnabled.Should().BeFalse();
        }
    }
}
