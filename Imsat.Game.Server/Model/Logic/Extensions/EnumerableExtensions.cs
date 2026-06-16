using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Imsat.Game.Model.Extensions
{
    public static class EnumerableExtensions
    {
        public static ObservableCollection<T> ToObservableCollection<T>(this IEnumerable<T> array)
        {
            var coll = new ObservableCollection<T>();
            foreach ( var item in array)
            {
                coll.Add(item);
            }
            return coll;
        }
    }
}
