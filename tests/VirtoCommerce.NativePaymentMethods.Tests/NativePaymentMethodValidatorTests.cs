using System;
using System.Collections.Specialized;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Internal;
using Moq;
using VirtoCommerce.NativePaymentMethods.Core.Models;
using VirtoCommerce.NativePaymentMethods.Data.Services;
using VirtoCommerce.NativePaymentMethods.Data.Validation;
using VirtoCommerce.PaymentModule.Core.Model;
using VirtoCommerce.PaymentModule.Core.Services;
using VirtoCommerce.PaymentModule.Model.Requests;
using VirtoCommerce.Platform.Core.Common;
using VirtoCommerce.Platform.Core.Settings;
using Xunit;

namespace VirtoCommerce.NativePaymentMethods.Tests
{
    [Collection(PaymentMethodTypesCollection.Name)]
    public class NativePaymentMethodValidatorTests : IDisposable
    {
        private const string GatewayCode = "ValidatorTestGatewayCode";

        public NativePaymentMethodValidatorTests()
        {
            AbstractTypeFactory<PaymentMethod>.RegisterType<ValidatorTestGatewayPaymentMethod>();
        }

        public void Dispose()
        {
            AbstractTypeFactory<PaymentMethod>.RemoveType(nameof(ValidatorTestGatewayPaymentMethod));
            GC.SuppressFinalize(this);
        }

        [Theory]
        [InlineData(GatewayCode)]
        [InlineData("validatortestgatewaycode")]
        [InlineData(nameof(ValidatorTestGatewayPaymentMethod))]
        public void Validate_CodeOfAnotherPaymentMethod_IsInvalid(string code)
        {
            // Arrange
            var target = new NativePaymentMethodValidator();

            // Act
            var result = target.Validate(new NativePaymentMethod { Code = code, Name = "Cash" }, IncludeNewMethodRules);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(x => x.ErrorMessage.Contains(code));
        }

        [Fact]
        public void Validate_UnusedCode_IsValid()
        {
            // Arrange
            var target = new NativePaymentMethodValidator();

            // Act
            var result = target.Validate(new NativePaymentMethod { Code = "ValidatorTestUnusedCode", Name = "Cash" }, IncludeNewMethodRules);

            // Assert
            result.IsValid.Should().BeTrue();
        }

        [Fact]
        public void Validate_CodeOfTheSameNativeMethod_IsValid()
        {
            // Arrange
            var method = new NativePaymentMethod { Code = "ValidatorTestNativeCode", Name = "Cash", IsEnabled = true };
            var dynamicPaymentTypeService = new DynamicPaymentTypeService(
                Mock.Of<ISettingsRegistrar>(),
                Mock.Of<IPaymentMethodsSearchService>(),
                Mock.Of<IPaymentMethodsService>());
            dynamicPaymentTypeService.InitDynamicPaymentMethods([method]);

            var target = new NativePaymentMethodValidator();

            try
            {
                // Act
                var result = target.Validate(method, IncludeNewMethodRules);

                // Assert
                result.IsValid.Should().BeTrue();
            }
            finally
            {
                AbstractTypeFactory<PaymentMethod>.RemoveType($"DynamicPaymentMethod_{method.Code}");
            }
        }

        [Fact]
        public void Validate_CodeOfAnotherPaymentMethodWithoutNewMethodRules_IsValid()
        {
            // Arrange
            var target = new NativePaymentMethodValidator();

            // Act
            var result = target.Validate(new NativePaymentMethod { Code = GatewayCode, Name = "Cash" });

            // Assert
            result.IsValid.Should().BeTrue();
        }

        private static void IncludeNewMethodRules(ValidationStrategy<NativePaymentMethod> options)
        {
            options.IncludeRulesNotInRuleSet().IncludeRuleSets(NativePaymentMethodValidator.NewMethodRuleSet);
        }

        public class ValidatorTestGatewayPaymentMethod : PaymentMethod
        {
            public ValidatorTestGatewayPaymentMethod() : base(GatewayCode)
            {
            }

            public override PaymentMethodType PaymentMethodType => PaymentMethodType.Standard;

            public override PaymentMethodGroupType PaymentMethodGroupType => PaymentMethodGroupType.BankCard;

            public override Task<ProcessPaymentRequestResult> ProcessPaymentAsync(ProcessPaymentRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();

            public override Task<PostProcessPaymentRequestResult> PostProcessPaymentAsync(PostProcessPaymentRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();

            public override Task<VoidPaymentRequestResult> VoidProcessPaymentAsync(VoidPaymentRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();

            public override Task<CapturePaymentRequestResult> CaptureProcessPaymentAsync(CapturePaymentRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();

            public override Task<RefundPaymentRequestResult> RefundProcessPaymentAsync(RefundPaymentRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();

            public override Task<ValidatePostProcessRequestResult> ValidatePostProcessRequestAsync(NameValueCollection queryString, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        }
    }
}
