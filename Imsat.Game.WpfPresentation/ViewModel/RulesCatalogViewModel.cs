using GalaSoft.MvvmLight;
using Imsat.Fluent;
using Imsat.Game.DTO.OrderRules;
using Imsat.Game.WpfPresentation.Services;
using Imsat.Game.WpfPresentation.Services.Interfaces;
using Imsat.Game.WpfPresentation.View;
using Imsat.Game.WpfPresentation.ViewModel.OrderRules;
using Imsat.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using static Imsat.Game.DTO.OrderRules.OrderRuleModel;

namespace Imsat.Game.WpfPresentation.ViewModel
{
    public class RulesCatalogViewModel : ViewModelBase
    {
        public RulesCatalogViewModel(IGlobalRulesService rulesService,IMessageService messageService, IDialogService dialogService)
        {            
            _rulesService = rulesService;
            _messageService = messageService;
            _dialogService = dialogService;
            CmdRestoreDefaults = CommandFactory.CreateCommand(async () =>
            {
                try
                {
                    var def = await _rulesService.GetGlobalRulesDefault();                   
                    var setResp = await _rulesService.SetGlobalRules(def);
                    await Update();
                }
                catch (Exception ex)
                {
                    await _messageService.ShowError(ex, "Ошибка подключения", "Понятно");
                }
            });
            CmdExportToFile = CommandFactory.CreateCommand(async () =>
            {
                if (null == _dto) return;
                var response = await _dialogService.SaveFile(x =>
                {
                    x.Title = "Экспорт правил";
                    x.DefaultFileName = "rules.cztrules";
                    x.Filter = "Файлы правил (*.cztrules)|*.cztrules";
                });
                if (!response) return;
                try
                {
                    File.WriteAllText(response.FileName, Newtonsoft.Json.JsonConvert.SerializeObject(_dto,Newtonsoft.Json.Formatting.Indented));
                } catch { }
                          
            });
            CmdImportFromFile = CommandFactory.CreateCommand(async () =>
            {
                if (null == _dto) return;
                var response = await _dialogService.OpenFile("Импорт правил", "Файлы правил (*.cztrules)|*.cztrules");
                if (!response) return;
                try
                {
                    var dto = Newtonsoft.Json.JsonConvert.DeserializeObject<OrderRulesDto>(File.ReadAllText(response.FileName));
                    if (null == dto)
                    {
                        await _messageService.ShowError("Ну удалось прочитать данные", "Ошибка", "Понятно");
                        return;
                    }
                    await _rulesService.SetGlobalRules(dto);                                        
                    await Update();
                }
                catch { }
                
            });
            CmdSaveEditor = CommandFactory.CreateCommand(() =>EndEdit(true), () => CurrentEditor != null);
            CmdCancelEditor = CommandFactory.CreateCommand(() => EndEdit(null), () => CurrentEditor != null);
            CmdCreateRule = CommandFactory.CreateCommand(async () => await CreateRule());
            CmdDeleteRule = CommandFactory.CreateCommand<OrderRuleViewModel>(async x =>
            {
                if(null == x?.Model) return;
                var model = _dto?.Conditions?.FirstOrDefault(xx => xx == x.Model);
                if(null == model) return;
                var r = await _messageService.Confirm($"Вы собираетесь удалить правило.{Environment.NewLine}Продлолжить?", "Подтверждение удаления");
                if (r != true) return;
                var dto = new OrderRulesDto
                {
                    Version = _dto!.Version,
                    BlockContext = _dto!.BlockContext,
                    Conditions = _dto!.Conditions.Where(x => x != model).ToArray()
                };
                try
                {
                    await _rulesService.SetGlobalRules(dto);                    
                }
                catch { }
                finally
                {
                    await Update();
                };

            }, false);
            Update();
        }

        

        public object CurrentDataContext 
        {
            get
            {
                if (null != CurrentEditor) return CurrentEditor;
                return this;
            }
        }       
       
        public bool IsEditing => CurrentEditor != null;
        private OrderRuleEditorDialogViewModel? _currentEditor;
        private OrderRuleEditorDialogViewModel? CurrentEditor
        {
            get => _currentEditor;
            set
            {
                if (_currentEditor == value) return;
                Set(() => CurrentEditor, ref _currentEditor, value);
                (CmdSaveEditor as IManagableCommand)?.RaiseCanExecuteChanged();
                (CmdCancelEditor as IManagableCommand)?.RaiseCanExecuteChanged();
                RaisePropertyChanged(() => CurrentDataContext);
                RaisePropertyChanged(() => IsEditing);
            }
        }
        public ICommand CmdCreateRule { get; }
        private async Task CreateRule()
        {
            if (null == _dto) return;
            var vm = new OrderRuleViewModel(
                    ShowEditor,
                    () => new Serial(),
                    GetBlockDefinitions,
                    async (x, model) =>
                    {                        
                        var cond = new OrderRuleCondition() { Model = model };
                        x.ApplyModel(ref cond);
                        var dto = new OrderRulesDto
                        {
                            Version = _dto!.Version,
                            BlockContext = _dto!.BlockContext,
                            Conditions = _dto!.Conditions.Concat(new[] {cond}).ToArray()
                        };
                        try
                        {
                            await _rulesService.SetGlobalRules(dto);
                        }
                        catch { }
                        finally
                        {
                            await Update();
                        };
                    })
            {
                IsActive = true
            };
            await vm.Edit();

        }
        public ICommand CmdDeleteRule { get; }

        public ICommand CmdSaveEditor { get; } 
        public ICommand CmdCancelEditor { get; }
        private TaskCompletionSource<bool?>? _currentEditorTask;
        private readonly IGlobalRulesService _rulesService;
        private readonly IMessageService _messageService;
        private readonly IDialogService _dialogService;

        private void EndEdit(bool? result)
        {
            _currentEditorTask!.SetResult(result);
            _currentEditorTask = null;
            CurrentEditor = null;
        }
        
        private async Task<bool?> ShowEditor(OrderRuleEditorViewModel editor)
        {
            if (null != _currentEditorTask)
            {
                _currentEditorTask.SetResult(null);
                _currentEditorTask = null;
            }

            _currentEditorTask =  new TaskCompletionSource<bool?>();
            CurrentEditor = new  OrderRuleEditorDialogViewModel(this, editor);
            return await _currentEditorTask.Task;            
        }
        private ICollection<BlockDefinitionViewModel> GetBlockDefinitions()
            => _dto == null? new List<BlockDefinitionViewModel>()
            : _dto.BlockContext.Names
                .Select(nameref => new BlockDefinitionViewModel(nameref, _dto.BlockContext.Invoke))
            .ToList();


        private OrderRuleViewModel CreateRuleVm(OrderRuleCondition item)
        {          
            return OrderRuleViewModel.CreateFrom(item, ShowEditor, GetBlockDefinitions, async (x, model) =>
            {
                x.ApplyModel(ref item);
                item.Model = model;
                
                try
                {
                    await _rulesService.SetGlobalRules(_dto);
                }
                catch { }
                finally
                {
                    await Update();
                };
                //AppSettingsViewModel.Save();
            });
        }

        OrderRulesDto? _dto;
        private async Task Update()
        {
            _dto = null;
            
            try
            {
                _dto = await _rulesService.GetGlobalRules();
                
            }
            catch { _dto = null; }
            Rules.Clear();
            if (null == _dto) return;
            foreach (var item in _dto.Conditions)
            {
                Rules.Add(CreateRuleVm(item));
            }

        }
        public ICollection<OrderRuleViewModel> Rules { get; } = new ObservableCollection<OrderRuleViewModel>();
        public ICommand CmdRestoreDefaults { get; private set; }
        public ICommand CmdImportFromFile { get; private set; }
        public ICommand CmdExportToFile { get; private set; }


    }
    public class OrderRuleEditorDialogViewModel : ViewModelBase
    {
        private readonly RulesCatalogViewModel _host;

        public OrderRuleEditorDialogViewModel(RulesCatalogViewModel host, OrderRuleEditorViewModel editor)
        {
            _host = host;
            Editor = editor;
        }

        public OrderRuleEditorViewModel Editor { get; }
        public ICommand CmdSave => _host.CmdSaveEditor;
        public ICommand CmdCancel => _host.CmdCancelEditor;
    }
    public class OrderRuleViewModel : ViewModelBase
    {
        public OrderRuleViewModel(
            Func<OrderRuleEditorViewModel,Task<bool?>> showEditorAsync,
            Func<OrderRuleModel> getModel,            
            Func<IEnumerable<BlockDefinitionViewModel>> blocksRef,
            Action<OrderRuleViewModel, OrderRuleModel> updateModel            )
        {           
            CmdEdit = CommandFactory.CreateCommand(async () => await Edit(),true);
            _showEditorAsync = showEditorAsync;
            _getModel = getModel;
            _blocksRef = blocksRef;
            _updateModel = updateModel;
        }
        public static OrderRuleViewModel CreateFrom(
            OrderRuleCondition item,
            Func<OrderRuleEditorViewModel, Task<bool?>> showEditorAsync,
            Func<IEnumerable<BlockDefinitionViewModel>> blockDef,
            Action<OrderRuleViewModel, OrderRuleModel> updateModel)
        {
            return new OrderRuleViewModel(
                    showEditorAsync,
                    () => item.Model.Clone(),
                    blockDef,
                    updateModel)
            {
                Name = item.Name,
                Description = item.Description,
                TrainType = item.TrainType,
                StationType = item.StationType,
                IsUseTechServiceDuration = item.IsUseTechServiceDuration,
                IsActive = item.IsActive,
                Model = item
            };

        }
        public OrderRuleCondition? Model { get; private set; }
        public async Task<bool?> Edit()
        {
            var editor = OrderRuleEditorViewModel.Create(x =>
            {
                new OrderRuleJsonFormat.Director(_getModel(), x).Compute();
            }).Fluent(x =>
            {
                x.Name = Name;
                x.Description = Description;
                x.TrainType = TrainType;
                x.StationType = StationType;
                x.IsUseTechServiceDuration = IsUseTechServiceDuration;

                foreach (var block in _blocksRef())
                    x.BlockDefinitions.Add(block);
            });
            var result = await _showEditorAsync(editor);
            if (result != true) return result;
            Name = editor.Name;
            TrainType = editor.TrainType;
            StationType = editor.StationType;
            IsUseTechServiceDuration = editor.IsUseTechServiceDuration;
            Description = editor.Description;


            var b = new OrderRuleJsonFormat.Builder();
            new OrderRuleViewModelFormat.Director(editor.Root, b).Compute();
            _updateModel(this, b.Result);
            return true;
        }
        public ICommand CmdEdit { get; private set; }


        private string? _name;
        public string? Name
        {
            get => _name;
            set => Set(() => Name, ref _name, value);
        }
        private string? _decription;
        public string? Description
        {
            get => _decription;
            set => Set(() => Description, ref _decription, value);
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
        private bool _isActive = true;
        private readonly Func<OrderRuleEditorViewModel, Task<bool?>> _showEditorAsync;
        private readonly Func<OrderRuleModel> _getModel;
        private readonly Func<IEnumerable<BlockDefinitionViewModel>> _blocksRef;
        private readonly Action<OrderRuleViewModel, OrderRuleModel> _updateModel;

        public bool IsActive
        {
            get => _isActive;
            set { if(Set(()=>IsActive, ref _isActive, value))RaisePropertyChanged(()=>IsActiveWithSave);}
        }
        public bool IsActiveWithSave
        {
            get => _isActive;
            set
            {
                if (Set(() => IsActiveWithSave, ref _isActive, value))
                {
                    RaisePropertyChanged(() => IsActive);
                    var model = _getModel();
                    _updateModel(this, model);
                }
            }
        }
        public void ApplyModel(ref OrderRuleCondition item)
        {
            item.Name = Name;
            item.Description = Description;
            item.StationType = StationType;
            item.IsUseTechServiceDuration = IsUseTechServiceDuration;
            item.TrainType = TrainType;
            item.IsActive = IsActive;
        }




    }
}
