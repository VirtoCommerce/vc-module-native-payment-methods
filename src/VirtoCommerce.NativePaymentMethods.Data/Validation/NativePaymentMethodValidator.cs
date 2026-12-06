using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using FluentValidation;
using VirtoCommerce.NativePaymentMethods.Core.Models;
using VirtoCommerce.PaymentModule.Core.Model;
using VirtoCommerce.Platform.Core.Common;

namespace VirtoCommerce.NativePaymentMethods.Data.Validation
{
    public class NativePaymentMethodValidator : AbstractValidator<NativePaymentMethod>
    {
        public const string NewMethodRuleSet = "NewMethod";

        private readonly string _codeValidationMessage = "Code {0} can contain only Latin letters, digits, underscores ('_').";
        private readonly string _codeInUseValidationMessage = "Code {0} is already used by another payment method.";
        private readonly int _maxLength = 128;

        public NativePaymentMethodValidator()
        {
            RuleFor(method => method.Code)
            .NotNull().NotEmpty()
            .WithMessage(x => $"Code is null or empty")
            .MaximumLength(_maxLength)
            .Matches(@"^([_|0-9A-Za-z]+)$", RegexOptions.Compiled | RegexOptions.IgnoreCase)
            .WithMessage(method => string.Format(_codeValidationMessage, method.Code));

            // The code of an existing method is not changed on update, so only a new method's code is checked
            RuleSet(NewMethodRuleSet, () =>
            {
                RuleFor(method => method.Code)
                .Must(code => !IsUsedByAnotherPaymentMethod(code))
                .WithMessage(method => string.Format(_codeInUseValidationMessage, method.Code));
            });
        }

        /// <summary>
        /// Checks the code against the codes and type names of the payment methods registered by other modules.
        /// </summary>
        protected virtual bool IsUsedByAnotherPaymentMethod(string code)
        {
            return !string.IsNullOrEmpty(code) &&
                GetCodesOfOtherPaymentMethods().Contains(code, StringComparer.OrdinalIgnoreCase);
        }

        protected virtual IEnumerable<string> GetCodesOfOtherPaymentMethods()
        {
            // Native payment method types are skipped: their codes are unique in the native payment methods table
            return AbstractTypeFactory<PaymentMethod>.AllTypeInfos
                .Where(x => !typeof(NativePaymentMethod).IsAssignableFrom(x.Type))
                .SelectMany(x => new[] { x.TypeName, AbstractTypeFactory<PaymentMethod>.TryCreateInstance(x.TypeName)?.Code });
        }
    }
}
