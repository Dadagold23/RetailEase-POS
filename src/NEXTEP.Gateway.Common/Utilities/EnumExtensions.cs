using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Utilities
{
    public static class EnumExtensions
    {
        public static string GetDescription(this Enum TEnum)
        {
            DescriptionAttribute attribute = TEnum?.GetType()
                ?.GetField(TEnum.ToString())
                ?.GetCustomAttributes(typeof(DescriptionAttribute), false)
                ?.SingleOrDefault() as DescriptionAttribute;
            return attribute == null ? TEnum.ToString() : attribute.Description;
        }
    }
}
