using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modon.Citizen.DTO.Enumerations
{
    public static class EnumHelper
    {
        public static string GetDescription<TEnum>(int value) where TEnum : struct, IConvertible
        {
            if (!typeof(TEnum).IsEnum)
                return string.Empty;

            var enumValue = (TEnum)(object)value;
            var fieldInfo = enumValue.GetType().GetField(enumValue.ToString());

            if (fieldInfo != null)
            {
                var attributes = (DescriptionAttribute[])fieldInfo
                    .GetCustomAttributes(typeof(DescriptionAttribute), false);

                if (attributes.Length > 0)
                    return attributes[0].Description;
            }

            return enumValue.ToString();
        }
    }
}
