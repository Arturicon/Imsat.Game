using System;
using System.Linq;
using static Imsat.Game.DTO.OrderRules.OrderRuleModel;
using static Imsat.Game.DTO.OperationType;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using Newtonsoft.Json.Converters;
using System.ComponentModel;
using Imsat.Game.DTO;
using System.Text.Json;
using Imsat.Game.DTO.OrderRules;

namespace Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns
{

    public class TrainPatternsCatalog
    {
        static TrainPatternsCatalog()
        {
            RestoreDefaults();
        }
        public class TrainPatternsCatalogDefault : TrainPatternsCatalog
        {
            [JsonIgnore]
            [Newtonsoft.Json.JsonIgnore]
            public OrderRuleModel Test => _modelPhase2Shunting5.Clone();
            [JsonIgnore]
            [Newtonsoft.Json.JsonIgnore]
            public string PatternPhase1Black1 => _modelPhase1Black1.ToRegexPattern(BlockContext);
            [JsonIgnore]
            [Newtonsoft.Json.JsonIgnore]
            public string PatternPhase1Blue1 => _modelPhase1Blue1.ToRegexPattern(BlockContext);
            [JsonIgnore]
            [Newtonsoft.Json.JsonIgnore]
            public string PatternPhase2Black1 => _modelPhase2Black1.ToRegexPattern(BlockContext);
            [JsonIgnore]
            [Newtonsoft.Json.JsonIgnore]
            public string PatternPhase2Black2 => _modelPhase2Black2.ToRegexPattern(BlockContext);
            [JsonIgnore]
            [Newtonsoft.Json.JsonIgnore]
            public string PatternPhase2Black3 => _modelPhase2Black3.ToRegexPattern(BlockContext);
            [JsonIgnore]
            [Newtonsoft.Json.JsonIgnore]
            public string PatternPhase2Shunting1 => _modelPhase2Shunting1.ToRegexPattern(BlockContext);
            [JsonIgnore]
            [Newtonsoft.Json.JsonIgnore]
            public string PatternPhase2Shunting2 => _modelPhase2Shunting2.ToRegexPattern(BlockContext);
            [JsonIgnore]
            [Newtonsoft.Json.JsonIgnore]
            public string PatternPhase2Shunting3 => _modelPhase2Shunting3.ToRegexPattern(BlockContext);
            [JsonIgnore]
            [Newtonsoft.Json.JsonIgnore]
            public string PatternPhase2Shunting4 => _modelPhase2Shunting4.ToRegexPattern(BlockContext);
            [JsonIgnore]
            [Newtonsoft.Json.JsonIgnore]
            public string PatternPhase2Shunting5 => _modelPhase2Shunting5.ToRegexPattern(BlockContext);
            [JsonIgnore]
            [Newtonsoft.Json.JsonIgnore]
            public string PatternPhase2Shunting6 => _modelPhase2Shunting6.ToRegexPattern(BlockContext);
            private OrderRuleModel _modelPhase1Black1, _modelPhase1Blue1, _modelPhase2Black1, _modelPhase2Black2, _modelPhase2Black3;
            private OrderRuleModel _modelPhase2Shunting1, _modelPhase2Shunting2, _modelPhase2Shunting3, _modelPhase2Shunting4, _modelPhase2Shunting5, _modelPhase2Shunting6;
            internal TrainPatternsCatalogDefault()
            {                
                BlockContext
                    .RegisterBlock("Маневровая отцепка + работа (bad)",
            new Serial(
                    UncouplingShunting,
                    Fixation,
                    ShuntingWork,
                    ShuntingWork, // Второй раз не нужно кмк
                    Fixation,
                    UncouplingShunting
                )

            )
            .RegisterBlock("Маневровая отцепка + работа",
            new Serial(
                    UncouplingShunting,
                    Fixation,
                    ShuntingWork,
                    Fixation,
                    UncouplingShunting
                ))
            .RegisterBlock("Маневровая отцепка + работа с прелюдией",
            new Serial(
                ShuntingWork,
                AcceptanceAndDelivery,
                new BlockRef("Маневровая отцепка + работа")
                ))
            .RegisterBlock("Техническое облуживание и осмотр",
            new SerialAnyOrder(TechService, (CommercialInspection, true)))
            .RegisterBlock("Техническое облуживание и осмотр (обязательное)",
            new Serial(TechService, CommercialInspection))
            .RegisterBlock("Прибытие с отцепкой",
            new Serial(
                Arrival,
                Fixation,
                Uncoupling))
            .RegisterBlock("Подготовка к отправлению",
            new Serial(
                Uncoupling,
                ReduceBrake,
                Fixation));

                _modelPhase1Black1 = new Or(
                new Serial(
                    Arrival,
                    Fixation,
                    ReduceBrake,
                    Fixation,
                    Departure
                    ),
                new Serial(
                    Arrival,
                    ReduceBrake,
                    Departure
                    )
                );
                Conditions.Add(new OrderRuleCondition { StationType = StationType.One, TrainType = TrainType.UsualTrain, Model = _modelPhase1Black1 });

                _modelPhase1Blue1 = new Serial(
                    Arrival,
                    Fixation,
                    Uncoupling,
                    TechService,
                    "Подготовка к отправлению",
                    Departure
                    );
                Conditions.Add(new OrderRuleCondition { StationType = StationType.One, TrainType = TrainType.P1LocoServeTrain, Model = _modelPhase1Blue1 });


                _modelPhase2Black1 = new Serial(
                    Arrival,
                    new Serial(
                        true,
                        Fixation,
                        Uncoupling,
                        (CommercialInspection, true),
                        "Подготовка к отправлению"
                        ),
                    Departure
                    );
                Conditions.Add(new OrderRuleCondition { StationType = StationType.Two, TrainType = TrainType.UsualTrain, Model = _modelPhase2Black1 });


                _modelPhase2Black2 = new Serial(
                    Arrival,
                    CommercialInspection,
                    ReduceBrake,
                    Departure
                    );
                Conditions.Add(new OrderRuleCondition { StationType = StationType.Two, TrainType = TrainType.UsualTrain, Model = _modelPhase2Black2 });
                _modelPhase2Black3 = new Serial(Arrival, CommercialInspection, Departure);
                Conditions.Add(new OrderRuleCondition { StationType = StationType.Two, TrainType = TrainType.UsualTrain, Model = _modelPhase2Black3 });

                //приходящий маневровый                        
                _modelPhase2Shunting1 = new Serial(
                    "Прибытие с отцепкой",
                    "Техническое облуживание и осмотр",
                    "Маневровая отцепка + работа (bad)",
                    Loading,
                    Downtime,
                    "Маневровая отцепка + работа (bad)",
                    Loading
                    );
                Conditions.Add(new OrderRuleCondition { StationType = StationType.Two, TrainType = TrainType.P2ShuntingTrain, Model = _modelPhase2Shunting1 });

                //приходящий маневровый
                _modelPhase2Shunting2 = new Serial(
                    "Прибытие с отцепкой",
                    "Техническое облуживание и осмотр",
                    "Маневровая отцепка + работа (bad)",
                    Unloading,
                    Downtime,
                    "Маневровая отцепка + работа (bad)",
                    Unloading
                    );
                Conditions.Add(new OrderRuleCondition { StationType = StationType.Two, TrainType = TrainType.P2ShuntingTrain, Model = _modelPhase2Shunting2 });
                //отправляющейся маневровый. операцию 9 делать параллельно 8 или не делать, если на подъездном пути выполнялись приёмосдаточные операции
                var modelPhase2Shunting3Local = new Serial(
                    ShuntingWork,
                    AcceptanceAndDelivery,
                    "Маневровая отцепка + работа"
                    );
                _modelPhase2Shunting3 = new Serial(
                    modelPhase2Shunting3Local,
                    Downtime,
                    modelPhase2Shunting3Local,
                    "Техническое облуживание и осмотр",
                    "Подготовка к отправлению",
                    Departure
                    );
                Conditions.Add(new OrderRuleCondition { StationType = StationType.Two, TrainType = TrainType.P2ShuntingTrain, Model = _modelPhase2Shunting3 });

                //отправляющейся маневровый. операция 5 не делать, если будет  при отправлении будет выполняться коммерческий осмотр
                var modelPhase2Shunting4Local = new Serial(
                    ShuntingWork,
                    Optional(AcceptanceAndDelivery),
                    "Маневровая отцепка + работа"
                    );
                _modelPhase2Shunting4 = new Serial(
                    modelPhase2Shunting4Local,
                    Downtime,
                    modelPhase2Shunting4Local,
                    "Техническое облуживание и осмотр (обязательное)",
                    "Подготовка к отправлению",
                    Departure
                    );
                Conditions.Add(new OrderRuleCondition { StationType = StationType.Two, TrainType = TrainType.P2ShuntingTrain, Model = _modelPhase2Shunting4 });

                //отправляющейся маневровый. оперцию 8 выполнять на подъездном пути с каждой половинкой состава.
                //операцию 9 делать параллельно 8 или не делать, если на подъездном пути выполнялись приёмосдаточные операции
                var modelPhase2Shunting5Local = new Serial(
                    ShuntingWork,
                    new SerialAnyOrder(AcceptanceAndDelivery, TechService),
                    "Маневровая отцепка + работа"
                    );
                _modelPhase2Shunting5 = new Serial(
                    modelPhase2Shunting5Local,
                    Downtime,
                    modelPhase2Shunting5Local,
                    Optional(CommercialInspection),
                    "Подготовка к отправлению",
                    Departure
                    );
                Conditions.Add(new OrderRuleCondition
                {
                    StationType = StationType.Two,
                    TrainType = TrainType.P2ShuntingTrain,
                    Model = _modelPhase2Shunting5,
                    IsUseTechServiceDuration = true,
                    Description = new Func<string>(() =>
                    {
                        var sb = new StringBuilder();
                        sb.AppendLine("отправляющейся маневровый. оперцию 8 выполнять на подъездном пути с каждой половинкой состава.");
                        sb.AppendLine("операцию 9 делать параллельно 8 или не делать, если на подъездном пути выполнялись приёмосдаточные операции");
                        return sb.ToString();
                    })()
                });


                //отправляющейся маневровый. оперцию 8 выполнять на подъездном пути с каждой половинкой состава. Вместо приёмосдаточные операции
                var modelPhase2Shunting6Local = new Serial(
                        ShuntingWork, TechService,
                        "Маневровая отцепка + работа"
                    );
                _modelPhase2Shunting6 = new Serial(
                    modelPhase2Shunting6Local,
                    Downtime,
                    modelPhase2Shunting6Local,
                    CommercialInspection,
                    "Подготовка к отправлению",
                    Departure
                    );
                Conditions.Add(new OrderRuleCondition { StationType = StationType.Two, TrainType = TrainType.P2ShuntingTrain, Model = _modelPhase2Shunting6, IsUseTechServiceDuration = true });

            }

        }
        [JsonIgnore]
        public static TrainPatternsCatalogDefault Default { get; private set; } = new TrainPatternsCatalogDefault();        

        public OrderRuleBlockContext BlockContext { get; set; } = new OrderRuleBlockContext();

        public static TrainPatternsCatalog Instance { get; private set; }// = new TrainPatternsCatalogDefault();
        public static void RestoreDefaults() => Initialize(new TrainPatternsCatalogDefault(),"default");
        public static void Initialize(TrainPatternsCatalog value, string version = null)
        {
            if (null == value) return;
            Instance = value; // maybe deep clone? the simplest solution at this time
            Version = version ?? DateTime.UtcNow.ToString();
        }
        public static string Version { get; private set; }

        public IEnumerable<OrderRuleCondition> Get(TrainType trainType, StationType stationType)
        {
            return Conditions
                .Where(x=>x.IsActive)
                .Where(x => x.TrainType == trainType)                
                .Where(x => x.StationType == stationType);
        }
        
        public List<OrderRuleCondition> Conditions { get; set; } = new List<OrderRuleCondition>();

        public TrainPatternsCatalog Clone()
        {
            var json = JsonSerializer.Serialize(this);
            var model = JsonSerializer.Deserialize<TrainPatternsCatalog>(json);
            return model;
        }
        
    }
    
    
}
