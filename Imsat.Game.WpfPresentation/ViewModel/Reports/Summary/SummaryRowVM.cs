using GalaSoft.MvvmLight;
using Imsat.Game.WpfPresentation.Settings;
using System;

namespace Imsat.Game.WpfPresentation.ViewModel.Reports.Summary
{
    public class SummaryRowVM : ViewModelBase
    {
        private double _width;

        public SummaryRowVM(SystemSettings systemSettings)
        {
            Arrivings = new SingleParamVM(systemSettings);
            Departures = new SingleParamVM(systemSettings);
            Sum = new SingleParamVM(systemSettings);
        }

        public string Member { get; set; }
        public SingleParamVM Arrivings { get; } 
        public SingleParamVM Departures { get; }
        public SingleParamVM Sum { get; }

        public double Width
        {
            get { return _width; }
            set { _width = value; RaisePropertyChanged(); }
        }

        public class Factory : DiFactory<SummaryRowVM>
        {
            public Factory(IServiceProvider serviceProvider) : base(serviceProvider)
            {
            }
        }
    }
}
