using Imsat.Game.DTO.DTos.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;

namespace Imsat.Game.Model.Extensions
{
    public static class ObjectExtensions
    {
        public static void CopyProperties<T>(this T target, T source) where T : class
        {
            var targetProperties = target.GetType().GetProperties();
            var sourcePropirties = source.GetType().GetProperties();
            foreach (var sourceProperty in sourcePropirties)
            {
                var valueType = sourceProperty.PropertyType.IsValueType;
                var targetProperty = targetProperties.First(x => x.Name == sourceProperty.Name);
                if (valueType)
                {
                    var value = sourceProperty.GetValue(source);
                    targetProperty.SetValue(target, value);
                }
                else
                {
                    targetProperty.GetValue(target).CopyProperties(sourceProperty.GetValue(source));
                }
                
            }
        }
    }
}
