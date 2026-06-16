using GalaSoft.MvvmLight;
using Imsat.Game.DTO.OrderRules;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Imsat.Game.WpfPresentation.ViewModel.OrderRules
{
    public class OrderRuleEditorViewModel : ViewModelBase
    {
        public static OrderRuleEditorViewModel Create(Action<IOrderRuleBuilder> execBuilder)
        {
            var b = new OrderRuleViewModelFormat.Builder();
            execBuilder(b);
            return new OrderRuleEditorViewModel { Root = b.Result };
        }
        private AbstractRuleViewModel? _root;
        public AbstractRuleViewModel? Root
        {
            get => _root;
            set => Set(() => Root, ref _root,value);
        }
        private string? _name;
        public string? Name
        {
            get => _name;
            set => Set(() => Name, ref _name, value);
        }
        private string? _description;
        public string? Description
        {
            get => _description;
            set => Set(() => Description, ref _description, value);
        }

        public IReadOnlyCollection<TrainTypeViewModel> TrainTypes => TrainTypeViewModel.AvaliableTypes;
        private TrainTypeViewModel _trainType = TrainTypeViewModel.Unknown;
        public TrainTypeViewModel TrainType
        {
            get => _trainType;
            set => Set(() => TrainType, ref _trainType, value ?? TrainTypeViewModel.Unknown);
        }
        public IReadOnlyCollection<StationTypeViewModel> StationTypes => StationTypeViewModel.AvaliableTypes;
        private StationTypeViewModel _stationType = StationTypeViewModel.Default;
        public StationTypeViewModel StationType
        {
            get => _stationType;
            set => Set(() => StationType, ref _stationType, value ?? StationTypeViewModel.Default);
        }
        private bool _isUseTechServiceDuration;


        public bool IsUseTechServiceDuration
        {
            get => _isUseTechServiceDuration;
            set => Set(() => IsUseTechServiceDuration, ref _isUseTechServiceDuration, value);
        }

        private bool _isShowAddSeparators;
        public bool IsShowAddSeparators
        {
            get => _isShowAddSeparators;
            set => Set(() => IsShowAddSeparators, ref _isShowAddSeparators, value);
        }
        public ObservableCollection<BlockDefinitionViewModel> BlockDefinitions { get; } = new ObservableCollection<BlockDefinitionViewModel>();
    }
    

}
