using System;
using System.Collections.Generic;
using System.Text;
using TheIsleAdminHelp.Core.Attributes;
using TheIsleAdminHelp.Core.Enums;

namespace TheIsleAdminHelp.Core.Extensions
{
    public static class DinosaurRaceExtensions
    {
        public static Diet GetDiet(this DinosaurRace dino)
        {
            var field = dino.GetType().GetField(dino.ToString());
            var attribute = (DietAttribute)Attribute.GetCustomAttribute(field, typeof(DietAttribute));

            return attribute?.DietType ?? Diet.None;
        }
    }
}
