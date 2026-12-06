using System.Collections.Specialized;
using System.Threading.Tasks;
using FluentAssertions;
using VirtoCommerce.NativePaymentMethods.Core;
using VirtoCommerce.NativePaymentMethods.Core.Models;
using VirtoCommerce.PaymentModule.Core.Model;
using VirtoCommerce.PaymentModule.Model.Requests;
using VirtoCommerce.Platform.Core.Settings;
using Xunit;

namespace VirtoCommerce.NativePaymentMethods.Tests
{
    public class NativePaymentMethodTests
    {
        [Fact]
        public async Task ValidatePostProcessRequestAsync_ByDefault_Fails()
        {
            // Arrange
            var target = new NativePaymentMethod();

            // Act
            var result = await target.ValidatePostProcessRequestAsync(new NameValueCollection(), TestContext.Current.CancellationToken);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.ErrorMessage.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task PostProcessPaymentAsync_ByDefault_DoesNotMarkPaid()
        {
            // Arrange
            var target = new NativePaymentMethod();

            // Act
            var result = await target.PostProcessPaymentAsync(new PostProcessPaymentRequest(), TestContext.Current.CancellationToken);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.NewPaymentStatus.Should().NotBe(PaymentStatus.Paid);
        }

        [Fact]
        public async Task ValidatePostProcessRequestAsync_MarkPaidOnAuthorizationEnabled_Succeeds()
        {
            // Arrange
            var target = GetMethodWithMarkPaidOnAuthorization(true);

            // Act
            var result = await target.ValidatePostProcessRequestAsync(new NameValueCollection(), TestContext.Current.CancellationToken);

            // Assert
            result.IsSuccess.Should().BeTrue();
        }

        [Fact]
        public async Task PostProcessPaymentAsync_MarkPaidOnAuthorizationEnabled_MarksPaid()
        {
            // Arrange
            var target = GetMethodWithMarkPaidOnAuthorization(true);

            // Act
            var result = await target.PostProcessPaymentAsync(new PostProcessPaymentRequest(), TestContext.Current.CancellationToken);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.NewPaymentStatus.Should().Be(PaymentStatus.Paid);
        }

        [Fact]
        public async Task PostProcessPaymentAsync_MarkPaidOnAuthorizationDisabled_DoesNotMarkPaid()
        {
            // Arrange
            var target = GetMethodWithMarkPaidOnAuthorization(false);

            // Act
            var result = await target.PostProcessPaymentAsync(new PostProcessPaymentRequest(), TestContext.Current.CancellationToken);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.NewPaymentStatus.Should().NotBe(PaymentStatus.Paid);
        }

        [Fact]
        public async Task CaptureProcessPaymentAsync_ByDefault_MarksPaid()
        {
            // Arrange
            var target = new NativePaymentMethod();

            // Act
            var result = await target.CaptureProcessPaymentAsync(new CapturePaymentRequest(), TestContext.Current.CancellationToken);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.NewPaymentStatus.Should().Be(PaymentStatus.Paid);
        }

        private static NativePaymentMethod GetMethodWithMarkPaidOnAuthorization(bool value)
        {
            return new NativePaymentMethod
            {
                Settings =
                [
                    new ObjectSettingEntry(ModuleConstants.Settings.StorePaymentMethod.MarkPaidOnAuthorization) { Value = value },
                ],
            };
        }
    }
}
