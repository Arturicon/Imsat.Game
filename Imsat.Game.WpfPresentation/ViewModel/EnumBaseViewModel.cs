using Imsat.Collections.Generic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Imsat.Game.WpfPresentation.ViewModel
{
    public class EnumBaseViewModel<TEnum, TConcrete>
        where TConcrete : EnumBaseViewModel<TEnum, TConcrete>,new()
        where TEnum : struct, Enum
    {
        protected EnumBaseViewModel(){ }
        protected EnumBaseViewModel(string name, TEnum value)
        {
            Name = name;
            Value = value;
        }        

        public string Name { get; private set; }
        public TEnum Value { get; private set; }
        public static IReadOnlyCollection<TConcrete> AvaliableTypes { get; }= GetAvaliableTypes().ToReadOnlyCollection();
        private static IEnumerable<TConcrete> GetAvaliableTypes()
        {
            foreach (var value in Enum.GetValues(typeof(TEnum)).OfType<TEnum>())
                yield return new TConcrete { Value = value, Name = GetNames(value).First() };
        }
        private static IEnumerable<string> GetNames(TEnum value)
        {
            var desc = value.GetAttributeOfType<DescriptionAttribute>();
            if (desc != null) yield return desc.Description;
            yield return value.ToString();
        }
    }

}
