using System.Collections.Generic;
using System.Linq;
using VirtoCommerce.Platform.Core.Settings;

namespace VirtoCommerce.NativePaymentMethods.Core
{
    public static class ModuleConstants
    {
        public const string NativePaymentMethodPrefix = "DynamicPaymentMethod";

        public static class Security
        {
            public static class Permissions
            {
                public const string Access = "NativePaymentMethods:access";
                public const string Create = "NativePaymentMethods:create";
                public const string Read = "NativePaymentMethods:read";
                public const string Update = "NativePaymentMethods:update";
                public const string Delete = "NativePaymentMethods:delete";

                public static string[] AllPermissions { get; } = { Read, Create, Access, Update, Delete };
            }
        }

        public static class Settings
        {
            public static class General
            {
                public static SettingDescriptor DefaultSetting { get; } = new SettingDescriptor
                {
                    Name = "NativePaymentMethods.DefaultSetting",
                    GroupName = "NativePaymentMethods|General",
                    ValueType = SettingValueType.ShortText
                };

                public static IEnumerable<SettingDescriptor> AllSettings
                {
                    get
                    {
                        yield return DefaultSetting;
                    }
                }
            }

            /// <summary>
            /// Settings of each native payment method in a store (registered for the dynamic payment method types only)
            /// </summary>
            public static class StorePaymentMethod
            {
                public static SettingDescriptor MarkPaidOnAuthorization { get; } = new SettingDescriptor
                {
                    Name = "NativePaymentMethods.MarkPaidOnAuthorization",
                    GroupName = "NativePaymentMethods|General",
                    ValueType = SettingValueType.Boolean,
                    DefaultValue = false,
                };

                public static IEnumerable<SettingDescriptor> StoreSettings
                {
                    get
                    {
                        yield return MarkPaidOnAuthorization;
                    }
                }
            }

            public static IEnumerable<SettingDescriptor> AllSettings
            {
                get
                {
                    // The settings manager reads only registered settings: store settings of the method types are registered too
                    return General.AllSettings.Concat(StorePaymentMethod.StoreSettings);
                }
            }
        }
    }
}
