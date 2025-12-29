using System;
using System.Collections.Generic;
using System.Text;
using TheIsleAdminHelp.Core.Enums;

namespace TheIsleAdminHelp.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class DietAttribute : Attribute
    {
        public Diet DietType { get; }
        public DietAttribute(Diet dietType) => DietType = dietType;
    }
}
