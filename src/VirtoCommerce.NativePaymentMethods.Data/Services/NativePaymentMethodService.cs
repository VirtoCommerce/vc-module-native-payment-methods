using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using VirtoCommerce.NativePaymentMethods.Core.Events;
using VirtoCommerce.NativePaymentMethods.Core.Models;
using VirtoCommerce.NativePaymentMethods.Core.Services;
using VirtoCommerce.NativePaymentMethods.Data.Models;
using VirtoCommerce.NativePaymentMethods.Data.Repositories;
using VirtoCommerce.NativePaymentMethods.Data.Validation;
using VirtoCommerce.Platform.Core.Caching;
using VirtoCommerce.Platform.Core.Common;
using VirtoCommerce.Platform.Core.Events;
using VirtoCommerce.Platform.Data.GenericCrud;

namespace VirtoCommerce.NativePaymentMethods.Data.Services
{
    public class NativePaymentMethodService : CrudService<NativePaymentMethod, NativePaymentMethodEntity, PaymentMethodChangingEvent, PaymentMethodChangedEvent>, INativePaymentMethodService
    {
        private readonly IDynamicPaymentTypeService _dynamicPaymentTypeService;
        private readonly AbstractValidator<NativePaymentMethod> _nativePaymentMethodValidator;

        public NativePaymentMethodService(
            Func<INativePaymentMethodsRepository> repositoryFactory,
            IPlatformMemoryCache platformMemoryCache,
            IEventPublisher eventPublisher,
            IDynamicPaymentTypeService dynamicPaymentTypeService,
            AbstractValidator<NativePaymentMethod> nativePaymentMethodValidator)
            : base(repositoryFactory, platformMemoryCache, eventPublisher)
        {
            _dynamicPaymentTypeService = dynamicPaymentTypeService;
            _nativePaymentMethodValidator = nativePaymentMethodValidator;
        }

        protected override Task<IList<NativePaymentMethodEntity>> LoadEntities(IRepository repository, IList<string> ids, string responseGroup)
        {
            return ((INativePaymentMethodsRepository)repository).GetPaymentMethodsByIdsAsync(ids);
        }

        protected override async Task BeforeSaveChanges(IList<NativePaymentMethod> models)
        {
            var existingIds = await GetExistingIdsAsync(models);

            foreach (var method in models)
            {
                await _nativePaymentMethodValidator.ValidateAsync(method, options =>
                {
                    options.IncludeRulesNotInRuleSet();

                    if (!existingIds.Contains(method.Id))
                    {
                        options.IncludeRuleSets(NativePaymentMethodValidator.NewMethodRuleSet);
                    }

                    options.ThrowOnFailures();
                });
            }

            await base.BeforeSaveChanges(models);
        }

        protected virtual async Task<ISet<string>> GetExistingIdsAsync(IList<NativePaymentMethod> models)
        {
            var ids = models.Where(x => !string.IsNullOrEmpty(x.Id)).Select(x => x.Id).ToList();

            if (ids.Count == 0)
            {
                return new HashSet<string>();
            }

            var existingMethods = await GetAsync(ids, responseGroup: null, clone: false);

            return existingMethods.Select(x => x.Id).ToHashSet();
        }

        protected override async Task AfterSaveChangesAsync(IList<NativePaymentMethod> models, IList<GenericChangedEntry<NativePaymentMethod>> changedEntries)
        {
            await base.AfterSaveChangesAsync(models, changedEntries);

            var methodsToUpdate = new List<NativePaymentMethod>();
            var methodsToDelete = new List<NativePaymentMethod>();

            foreach (var changedEntry in changedEntries)
            {
                // added active
                if (changedEntry.NewEntry.IsEnabled)
                {
                    methodsToUpdate.Add(changedEntry.NewEntry);
                }

                // disabled
                if (!changedEntry.NewEntry.IsEnabled && changedEntry.OldEntry.IsEnabled)
                {
                    methodsToDelete.Add(changedEntry.NewEntry);
                }
            }

            if (methodsToUpdate.Any())
            {
                await _dynamicPaymentTypeService.RegisterDynamicPaymentMethodsAsync(methodsToUpdate);
            }

            if (methodsToDelete.Any())
            {
                await _dynamicPaymentTypeService.DeleteDynamicPaymentMethodsAsync(methodsToDelete);
            }
        }

        protected override async Task AfterDeleteAsync(IList<NativePaymentMethod> models, IList<GenericChangedEntry<NativePaymentMethod>> changedEntries)
        {
            await base.AfterDeleteAsync(models, changedEntries);

            if (models.Any())
            {
                await _dynamicPaymentTypeService.DeleteDynamicPaymentMethodsAsync(models);
            }
        }
    }
}
