using Imsat.Wpf.Behaviors;
using System;
using System.Windows;

namespace Imsat.Game.WpfPresentation.LocalBehaviors
{
    public class DropDataBehavior : DropBehavior
    {
        protected override object Convert(IDataObject arg)
        {
            if (null == arg) return null;
            if (null == DataTypes) return null;
            foreach (var type in DataTypes)
            {
                if(arg.GetDataPresent(type))
                    return arg.GetData(type);
            }

            return null;
        }

        public Type[] DataTypes { get; set; }
    }

}
