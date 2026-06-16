using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;

namespace Imsat.Game.WpfPresentation.ViewModel
{
    public class VtdLoadingVM : ViewModelBase, IDataErrorInfo
    {
        public IEnumerable<int> VdtPages => _idsString.Split(',').Select(x => int.Parse(x));
        private string _idsString;
        public string IdsString
        {
            get { return _idsString; }
            set { _idsString = value; RaisePropertyChanged(); }
        }

        public string Error
        {
            get { throw new NotImplementedException(); }
        }

        public string this[string columnName]
        {
            get
            {
                string error = String.Empty;
                if (!IdsString.Split(',').Select(x => int.TryParse(x, out int _)).All(x => x)) 
                {
                    error = "Неверно задан формат id листов";
                }
                return error;
            }
        }

        public VtdLoadingVM(IEnumerable<int> ids)
        {
            IdsString = string.Join(",", ids);
        }
    }
}
