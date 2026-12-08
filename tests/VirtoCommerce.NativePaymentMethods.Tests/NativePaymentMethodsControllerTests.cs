using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using VirtoCommerce.NativePaymentMethods.Core;
using VirtoCommerce.NativePaymentMethods.Core.Models;
using VirtoCommerce.NativePaymentMethods.Core.Services;
using VirtoCommerce.NativePaymentMethods.Web.Controllers.Api;
using Xunit;

namespace VirtoCommerce.NativePaymentMethods.Tests
{
    public class NativePaymentMethodsControllerTests
    {
        private const string ExistingId = "existing-id";

        private readonly Mock<INativePaymentMethodService> _paymentMethodServiceMock = new();
        private readonly Mock<INativePaymentMethodSearchService> _searchServiceMock = new();
        private readonly Mock<IAuthorizationService> _authorizationServiceMock = new();

        public NativePaymentMethodsControllerTests()
        {
            _paymentMethodServiceMock
                .Setup(x => x.GetAsync(It.IsAny<IList<string>>(), It.IsAny<string>(), It.IsAny<bool>()))
                .ReturnsAsync((IList<string> ids, string _, bool _) =>
                    ids.Contains(ExistingId)
                        ? new List<NativePaymentMethod> { new() { Id = ExistingId, Code = "Cash" } }
                        : new List<NativePaymentMethod>());
        }

        [Fact]
        public async Task AddOrUpdate_ExistingMethodWithoutUpdatePermission_IsForbiddenAndNotSaved()
        {
            // Arrange
            var target = GetController(hasUpdatePermission: false);

            // Act
            var result = await target.AddOrUpdate(new NativePaymentMethod { Id = ExistingId, Code = "Cash", Name = "Renamed" });

            // Assert
            result.Should().BeOfType<ForbidResult>();
            _paymentMethodServiceMock.Verify(x => x.SaveChangesAsync(It.IsAny<IList<NativePaymentMethod>>()), Times.Never);
        }

        [Fact]
        public async Task AddOrUpdate_ExistingMethodWithUpdatePermission_IsSaved()
        {
            // Arrange
            var target = GetController(hasUpdatePermission: true);

            // Act
            var result = await target.AddOrUpdate(new NativePaymentMethod { Id = ExistingId, Code = "Cash", Name = "Renamed" });

            // Assert
            result.Should().BeOfType<OkResult>();
            _paymentMethodServiceMock.Verify(x => x.SaveChangesAsync(It.IsAny<IList<NativePaymentMethod>>()), Times.Once);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("new-id")]
        public async Task AddOrUpdate_NewMethodWithoutUpdatePermission_IsSaved(string id)
        {
            // Arrange
            var target = GetController(hasUpdatePermission: false);

            // Act
            var result = await target.AddOrUpdate(new NativePaymentMethod { Id = id, Code = "Cash", Name = "Cash" });

            // Assert
            result.Should().BeOfType<OkResult>();
            _paymentMethodServiceMock.Verify(x => x.SaveChangesAsync(It.IsAny<IList<NativePaymentMethod>>()), Times.Once);
        }

        private NativePaymentMethodsController GetController(bool hasUpdatePermission)
        {
            _authorizationServiceMock
                .Setup(x => x.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<object>(), ModuleConstants.Security.Permissions.Update))
                .ReturnsAsync(hasUpdatePermission ? AuthorizationResult.Success() : AuthorizationResult.Failed());

            return new NativePaymentMethodsController(
                _paymentMethodServiceMock.Object,
                _searchServiceMock.Object,
                _authorizationServiceMock.Object)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity()) },
                },
            };
        }
    }
}
