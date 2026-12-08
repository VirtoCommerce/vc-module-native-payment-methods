using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Moq;
using VirtoCommerce.NativePaymentMethods.Core.Models;
using VirtoCommerce.NativePaymentMethods.Core.Services;
using VirtoCommerce.NativePaymentMethods.Data.Repositories;
using VirtoCommerce.NativePaymentMethods.Data.Services;
using VirtoCommerce.NativePaymentMethods.Data.Validation;
using VirtoCommerce.Platform.Core.Caching;
using VirtoCommerce.Platform.Core.Events;
using Xunit;

namespace VirtoCommerce.NativePaymentMethods.Tests
{
    public class NativePaymentMethodServiceTests
    {
        private const string ExistingId = "existing-id";
        private const string ReservedCode = "ServiceTestReservedCode";

        [Fact]
        public async Task BeforeSaveChanges_NewMethodWithReservedCode_Throws()
        {
            // Arrange
            var target = new TestNativePaymentMethodService();

            // Act
            var act = () => target.CallBeforeSaveChanges(new NativePaymentMethod { Code = ReservedCode, Name = "Cash" });

            // Assert
            await act.Should().ThrowAsync<ValidationException>();
        }

        [Fact]
        public async Task BeforeSaveChanges_ExistingMethodWithReservedCode_DoesNotThrow()
        {
            // Arrange
            var target = new TestNativePaymentMethodService();

            // Act
            var act = () => target.CallBeforeSaveChanges(new NativePaymentMethod { Id = ExistingId, Code = ReservedCode, Name = "Cash", IsEnabled = false });

            // Assert
            await act.Should().NotThrowAsync();
        }

        [Fact]
        public async Task BeforeSaveChanges_ExistingMethodWithInvalidCode_Throws()
        {
            // Arrange
            var target = new TestNativePaymentMethodService();

            // Act
            var act = () => target.CallBeforeSaveChanges(new NativePaymentMethod { Id = ExistingId, Code = "Not valid", Name = "Cash" });

            // Assert
            await act.Should().ThrowAsync<ValidationException>();
        }

        private sealed class ReservedCodeValidator : NativePaymentMethodValidator
        {
            protected override IEnumerable<string> GetCodesOfOtherPaymentMethods()
            {
                return [ReservedCode];
            }
        }

        private sealed class TestNativePaymentMethodService : NativePaymentMethodService
        {
            public TestNativePaymentMethodService()
                : base(
                    Mock.Of<Func<INativePaymentMethodsRepository>>(),
                    Mock.Of<IPlatformMemoryCache>(),
                    Mock.Of<IEventPublisher>(),
                    Mock.Of<IDynamicPaymentTypeService>(),
                    new ReservedCodeValidator())
            {
            }

            public Task CallBeforeSaveChanges(NativePaymentMethod method)
            {
                return BeforeSaveChanges([method]);
            }

            public override Task<IList<NativePaymentMethod>> GetAsync(IList<string> ids, string responseGroup = null, bool clone = true)
            {
                IList<NativePaymentMethod> result = ids
                    .Where(x => x == ExistingId)
                    .Select(x => new NativePaymentMethod { Id = x, Code = ReservedCode })
                    .ToList();

                return Task.FromResult(result);
            }
        }
    }
}
