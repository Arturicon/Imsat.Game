using System;

namespace Imsat.Game.WpfPresentation
{
    public class ObservableValue<T>
    {
        public event Action<T> ChangedEvent;
        private T _value;
        public T Value
        {
            get { return _value; }
            set
            {
                if (!_value.Equals(value))
                {
                    _value = value;
                    ChangedEvent?.Invoke(_value);
                }
            }
        }
        public ObservableValue(T value)
        {
            Value = value;
        }
        public ObservableValue() { }
    }
}
