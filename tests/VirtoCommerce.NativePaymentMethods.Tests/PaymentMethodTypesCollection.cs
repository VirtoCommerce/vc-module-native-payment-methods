using Xunit;

namespace VirtoCommerce.NativePaymentMethods.Tests
{
    /// <summary>
    /// Tests that change the static AbstractTypeFactory&lt;PaymentMethod&gt; registrations do not run in parallel.
    /// </summary>
    [CollectionDefinition(Name, DisableParallelization = true)]
    public class PaymentMethodTypesCollection
    {
        public const string Name = "PaymentMethodTypes";
    }
}
