using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Text;

namespace Imsat.Game.WpfPresentation.ViewModel.Entity
{
    public class ParameterVM : ViewModelBase
    {
        private int _number;
        private string _name;
        private string _value;
        private string _measure;

        public ParameterVM(string value, string name, string measure, int number)
        {
            _value = value;
            _name = name;
            _measure = measure;
            _number = number;
        }

        public int Number
        {
            get { return _number; }
            set { _number = value; RaisePropertyChanged(); }
        }

        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                RaisePropertyChanged();
            }
        }
        public string Value
        {
            get => _value;
            set
            {
                _value = value;
                RaisePropertyChanged();
            }
        }

        public string Measure
        {
            get => _measure;
            set
            {
                _measure = value;
                RaisePropertyChanged();
            }
        }
    }
}
