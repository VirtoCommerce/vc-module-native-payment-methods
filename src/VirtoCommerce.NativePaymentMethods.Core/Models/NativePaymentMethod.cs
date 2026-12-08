using System;
using System.Collections.Specialized;
using System.Threading;
using System.Threading.Tasks;
using VirtoCommerce.PaymentModule.Core.Model;
using VirtoCommerce.PaymentModule.Model.Requests;
using VirtoCommerce.Platform.Core.Settings;

namespace VirtoCommerce.NativePaymentMethods.Core.Models
{
    public class NativePaymentMethod : PaymentMethod
    {
        public NativePaymentMethod() : base(null)
        {

        }

        protected const string AuthorizationNotSupportedMessage = "The payment is confirmed by the store.";

        public bool IsEnabled { get; set; }

        public override PaymentMethodType PaymentMethodType => PaymentMethodType.Unknown;

        public override PaymentMethodGroupType PaymentMethodGroupType => PaymentMethodGroupType.Manual;

        public override Task<ProcessPaymentRequestResult> ProcessPaymentAsync(ProcessPaymentRequest request, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new ProcessPaymentRequestResult { IsSuccess = true });
        }

        public override Task<PostProcessPaymentRequestResult> PostProcessPaymentAsync(PostProcessPaymentRequest request, CancellationToken cancellationToken = default)
        {
            var result = MarkPaidOnAuthorization
                ? new PostProcessPaymentRequestResult { IsSuccess = true, NewPaymentStatus = PaymentStatus.Paid }
                : new PostProcessPaymentRequestResult { IsSuccess = false, ErrorMessage = AuthorizationNotSupportedMessage };

            return Task.FromResult(result);
        }

        public override Task<VoidPaymentRequestResult> VoidProcessPaymentAsync(VoidPaymentRequest request, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new VoidPaymentRequestResult { IsSuccess = true, NewPaymentStatus = PaymentStatus.Voided });
        }

        public override Task<CapturePaymentRequestResult> CaptureProcessPaymentAsync(CapturePaymentRequest request, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new CapturePaymentRequestResult { IsSuccess = true, NewPaymentStatus = PaymentStatus.Paid });
        }

        public override Task<RefundPaymentRequestResult> RefundProcessPaymentAsync(RefundPaymentRequest request, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public override Task<ValidatePostProcessRequestResult> ValidatePostProcessRequestAsync(NameValueCollection queryString, CancellationToken cancellationToken = default)
        {
            var result = MarkPaidOnAuthorization
                ? new ValidatePostProcessRequestResult { IsSuccess = true }
                : new ValidatePostProcessRequestResult { IsSuccess = false, ErrorMessage = AuthorizationNotSupportedMessage };

            return Task.FromResult(result);
        }

        /// <summary>
        /// Whether payment authorization (post-processing) marks the payment as Paid. Off by default:
        /// the payment is confirmed in the back office.
        /// </summary>
        protected virtual bool MarkPaidOnAuthorization =>
            Settings?.GetValue<bool>(ModuleConstants.Settings.StorePaymentMethod.MarkPaidOnAuthorization) == true;
    }
}
