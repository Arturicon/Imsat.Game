using Imsat.Game.Model.AnalizeLogic.TrainCorrectnessPatterns;
using Imsat.Game.WpfPresentation.ViewModel.OrderRules;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;
using static Imsat.Game.DTO.OrderRules.OrderRuleModel;
using static Imsat.Game.DTO.OperationType;
using Group = Imsat.Game.DTO.OrderRules.OrderRuleModel.Group;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Imsat.Game.DTO;
using Imsat.Game.DTO.OrderRules;

namespace TestProject
{
    public class TestOrderRuleFormats
    {
        [SetUp]
        public void Setup()
        {
            
        }
        private void Test(Action<IOrderRuleBuilder> director, string expected, OrderRuleBlockContext context = null)
        {
            TestRegex(director, expected, context);
            TestJson(director, expected, context);
            TestVm(director, expected, context);
        }
        private void TestVm(Action<IOrderRuleBuilder> director, string expected, OrderRuleBlockContext context = null)
        {
            var dtoBuilder = new OrderRuleViewModelFormat.Builder();
            director(dtoBuilder);
            var regexb = new OrderRuleRegexBuilder(context);

            new OrderRuleViewModelFormat.Director(dtoBuilder.Result, regexb).Compute();

            Assert.That(regexb.Pattern, Is.EqualTo(expected));
        }
        private void TestJson(Action<IOrderRuleBuilder> director, string expected, OrderRuleBlockContext context = null)
        {
            var dtoBuilder = new OrderRuleJsonFormat.Builder();
            director(dtoBuilder);

            var dtoBuilder2 = new OrderRuleJsonFormat.Builder();
            new OrderRuleJsonFormat.Director(dtoBuilder.Result,dtoBuilder2).Compute();

            var json = JsonSerializer.Serialize(dtoBuilder.Result);
            var json2 = JsonSerializer.Serialize(dtoBuilder2.Result);
            Assert.That(json, Is.EqualTo(json2));

            var b = new OrderRuleRegexBuilder(context);
            new OrderRuleJsonFormat.Director(JsonSerializer.Deserialize<OrderRuleModel>(json), b).Compute();
            Assert.That(b.Pattern, Is.EqualTo(expected));
        }
        private void TestRegex(Action<IOrderRuleBuilder> director, string expected, OrderRuleBlockContext context = null)
        {
            var b = new OrderRuleRegexBuilder(context);
            director(b);
            Assert.That(b.Pattern, Is.EqualTo(expected));
        }


        [Test]
        public void TestAnd()
        {
            var catalog = TrainPatternsCatalog.Default;
            const string expected = "^a(a|t?)?$";

            var builder =
            new OrderRuleRegexBuilder()
                .And(false,
                x => x.AddArrivalOperation()

                .Or(true,
                x => x
                .AddArrivalOperation()
                .AddDowntimeOperatin(true)
                )
                )
                .End()
                as OrderRuleRegexBuilder;

            var builder2 =
                 new OrderRuleRegexBuilder()
                 .BeginSerial(false)
                 .AddArrivalOperation()
                 .BeginOrGroup(true)
                 .AddArrivalOperation()
                 .AddDowntimeOperatin(true)
                 .EndGroup()
                 .EndGroup()
                 .End()
                 as OrderRuleRegexBuilder;

            Assert.That(builder.Pattern, Is.EqualTo(expected));
            Assert.That(builder2.Pattern, Is.EqualTo(expected));
        }
        [Test]
        public void TestPatternPhase1Black1()
        {
            //"(?(^acdcb$)|(^adb$))"
            var expected = TrainPatternsCatalog.Default.Get(TrainType.UsualTrain, StationType.One)
                .Single()
                .Model.ToRegexPattern(TrainPatternsCatalog.Default.BlockContext);// .PatternPhase1Black1;
            var b = new OrderRuleRegexBuilder();
            var director = new Action<IOrderRuleBuilder>(
                x => x
                .BeginOrGroup()
                //
                .BeginSerial()
                .AddArrivalOperation()
                .AddFixationOperation()
                .AddReduceBrakeOperation()
                .AddFixationOperation()
                .AddDepartureOperation()
                .EndGroup() //AND
                //
                .BeginSerial()
                .AddArrivalOperation()
                .AddReduceBrakeOperation()
                .AddDepartureOperation()
                .EndGroup() //AND
                .EndGroup() //OR                
                .End()
                );
            Test(director, expected);            
        }
        [Test]
        public void TestPatternPhase1Blue1()
        {
            //^acmemdcb$
            var expected = TrainPatternsCatalog.Default.Get(TrainType.P1LocoServeTrain, StationType.One)
                .Single()
                .Model.ToRegexPattern(TrainPatternsCatalog.Default.BlockContext);//(TrainPatternsCatalog.Default).PatternPhase1Blue1;            
            var director=new Action<IOrderRuleBuilder>(
                x => x                
                .AddArrivalOperation()
                .AddFixationOperation()
                .AddUncouplingOperation()
                .AddTechServiceOperation()
                .AddUncouplingOperation()
                .AddReduceBrakeOperation()
                .AddFixationOperation()
                .AddDepartureOperation()                
                .End()
                );
            Test(director, expected);            
        }
        [Test]
        public void TestPatternPhase2Black1ByModel()
        {
            //^a(cmn?mdc)?b$
            var expected = (TrainPatternsCatalog.Default).PatternPhase2Black1;
            var model = new OrderRuleModel.Serial(
                Arrival,
                new OrderRuleModel.Serial(
                    true,
                    Fixation,
                    Uncoupling,
                    Optional(CommercialInspection),
                    Uncoupling,
                    ReduceBrake,
                    Fixation
                    ),
                Departure
                );

            var director = new Action<IOrderRuleBuilder>(
                x => new OrderRuleJsonFormat.Director(model, x).Compute()
                );
            ;
            Test(director, expected);
        }

        [Test]
        public void TestPatternPhase2Black1()
        {
            //^a(cmn?mdc)?b$
            var expected = (TrainPatternsCatalog.Default).PatternPhase2Black1;            
            var director = new Action<IOrderRuleBuilder>(
                x => x
                .AddArrivalOperation()
                .BeginSerial(true)
                .AddFixationOperation()
                .AddUncouplingOperation()
                .AddCommercialInspectionOperation(true)
                .AddUncouplingOperation()
                .AddReduceBrakeOperation()
                .AddFixationOperation()
                .EndGroup() //AND opt
                .AddDepartureOperation()
                .End()
                );
            Test(director, expected);            
        }
        [Test]
        public void TestPatternPhase2Black2()
        {
            //^andb$
            var expected = TrainPatternsCatalog.Default.PatternPhase2Black2;
            
            var director = new Action<IOrderRuleBuilder>(
                x => x
                .AddArrivalOperation()
                .AddCommercialInspectionOperation()
                .AddReduceBrakeOperation()
                .AddDepartureOperation()
                .End()
                );
            Test(director, expected);            
        }
        [Test]
        public void TestPatternPhase2Black3()
        {
            //^anb$
            var expected = (TrainPatternsCatalog.Default).PatternPhase2Black3;
            
            var director = new Action<IOrderRuleBuilder>(
                x => x
                .AddArrivalOperation()
                .AddCommercialInspectionOperation()
                .AddDepartureOperation()
                .End()
                );
            Test(director, expected);            
        }
        [Test]
        public void TestPatternPhase2Shunting1()
        {
            //^acm((en?)|(n?e))scoocsrtscoocsr$
            var expected = (TrainPatternsCatalog.Default).PatternPhase2Shunting1;

            var sub = new Func<IOrderRuleBuilder, IOrderRuleBuilder>(
                x => x
                .AddUncouplingShuntingOperation()
                .AddFixationOperation()
                .AddShuntingWorkOperation()
                .AddShuntingWorkOperation()
                .AddFixationOperation()
                .AddUncouplingShuntingOperation()
                );
            var context = new OrderRuleBlockContext()
                .RegisterBlock("sub", sub);
            var director = new Action<IOrderRuleBuilder>(
                x => x
                .AddArrivalOperation()
                .AddFixationOperation()
                .AddUncouplingOperation()
                .BeginSerialAnyOrder()
                .AddTechServiceOperation()
                .AddCommercialInspectionOperation(true)
                .EndGroup()                           
                .BlockRef("sub")
                .AddLoadingOperation()
                .AddDowntimeOperatin()
                .BlockRef("sub")
                .AddLoadingOperation()
                .End()
                );
            Test(director, expected, context);            
        }
        [Test]
        public void TestPatternPhase2Shunting2()
        {
            //^acm((en?)|(n?e))scoocsqtscoocsq$
            var expected = (TrainPatternsCatalog.Default).PatternPhase2Shunting2;

            var sub = new Func<IOrderRuleBuilder, IOrderRuleBuilder>(
                x => x
                .AddUncouplingShuntingOperation()
                .AddFixationOperation()
                .AddShuntingWorkOperation()
                .AddShuntingWorkOperation()
                .AddFixationOperation()
                .AddUncouplingShuntingOperation()
                );
            var techComSub = new Func<IOrderRuleBuilder, IOrderRuleBuilder>(
                x => x
                .BeginOrGroup() //OR
                .BeginSerial()
                .AddTechServiceOperation()
                .AddCommercialInspectionOperation(true)
                .EndGroup()
                .BeginSerial()
                .AddCommercialInspectionOperation(true)
                .AddTechServiceOperation()
                .EndGroup()
                .EndGroup() //OR
                );

            var context =
                new OrderRuleBlockContext()
                .RegisterBlock("sub", sub)
                .RegisterBlock("techComSub", techComSub)
                ;
            var director = new Action<IOrderRuleBuilder>(
                x => x
                .AddArrivalOperation()
                .AddFixationOperation()
                .AddUncouplingOperation()
                .BlockRef("techComSub")
                .BlockRef("sub")
                .AddUnloadingOperation()
                .AddDowntimeOperatin()
                .BlockRef("sub")
                .AddUnloadingOperation()
                .End()
                );

            Test(director, expected, context);            
        }
        [Test]
        public void TestPatternPhase2Shunting3()
        {
            //^opscocstopscocs((en?)|(n?e))mdcb$
            var expected = TrainPatternsCatalog.Default.PatternPhase2Shunting3;

            //scocs
            var subUncouplingFixationShunting = new Func<IOrderRuleBuilder, IOrderRuleBuilder>(
                x => x
                .AddUncouplingShuntingOperation()
                .AddFixationOperation()
                .AddShuntingWorkOperation()
                .AddFixationOperation()
                .AddUncouplingShuntingOperation()
                );

            //opscocs
            var sub = new Func<IOrderRuleBuilder, IOrderRuleBuilder>(
                x => x
                .AddShuntingWorkOperation()
                .AddAcceptanceAndDeliveryOperation()
                .BlockRef("subUncouplingFixationShunting")
                );
            var techComSub = new Func<IOrderRuleBuilder, IOrderRuleBuilder>(
                x => x
                .BeginOrGroup() //OR
                .BeginSerial()
                .AddTechServiceOperation()
                .AddCommercialInspectionOperation(true)
                .EndGroup()
                .BeginSerial()
                .AddCommercialInspectionOperation(true)
                .AddTechServiceOperation()
                .EndGroup()
                .EndGroup() //OR
                );

            var context =
                new OrderRuleBlockContext()
                .RegisterBlock("sub", sub)
                .RegisterBlock("techComSub", techComSub)
                .RegisterBlock("subUncouplingFixationShunting", subUncouplingFixationShunting)
                ;
            var director = new Action<IOrderRuleBuilder>(
                x => x
                .BlockRef("sub")
                .AddDowntimeOperatin()
                .BlockRef("sub")
                .BlockRef("techComSub")
                .AddUncouplingOperation()
                .AddReduceBrakeOperation()
                .AddFixationOperation()
                .AddDepartureOperation()
                .End()
                );

            Test(director, expected, context);           
        }

        [Test]
        public void TestPatternPhase2Shunting4()
        {
            //^op?scocstop?scocsenmdcb$
            var expected = (TrainPatternsCatalog.Default).PatternPhase2Shunting4;

            //scocs
            var subUncouplingFixationShunting = new Func<IOrderRuleBuilder, IOrderRuleBuilder>(
                x => x
                .AddUncouplingShuntingOperation()
                .AddFixationOperation()
                .AddShuntingWorkOperation()
                .AddFixationOperation()
                .AddUncouplingShuntingOperation()
                );
            var sub = new Func<IOrderRuleBuilder, IOrderRuleBuilder>(
                x => x
                .AddShuntingWorkOperation()
                .AddAcceptanceAndDeliveryOperation(true)
                .BlockRef("subUncouplingFixationShunting")
                );




            var context =
                new OrderRuleBlockContext()
                .RegisterBlock("sub", sub)
                .RegisterBlock("subUncouplingFixationShunting", subUncouplingFixationShunting)
                ;
            var director = new Action<IOrderRuleBuilder>(
                x => x
                .BlockRef("sub")
                .AddDowntimeOperatin()
                .BlockRef("sub")

                .AddTechServiceOperation()
                .AddCommercialInspectionOperation()
                .AddUncouplingOperation()
                .AddReduceBrakeOperation()
                .AddFixationOperation()
                .AddDepartureOperation()

                .End()
                );

            Test(director, expected, context);            
        }
        [Test]
        public void TestPatternPhase2Shunting5()
        {
            //^o((pe)|(ep))scocsto((pe)|(ep))scocsn?mdcb$
            var expected = (TrainPatternsCatalog.Default).PatternPhase2Shunting5;

            //o((pe)|(ep))
            var sub1 = new Func<IOrderRuleBuilder, IOrderRuleBuilder>(
                x => x
                .AddShuntingWorkOperation()
                .AnyOrderOperations(OperationType.AcceptanceAndDelivery, OperationType.TechService)
                );
            //scocs
            var subUncouplingFixationShunting = new Func<IOrderRuleBuilder, IOrderRuleBuilder>(
                x => x.Op(
                    OperationType.UncouplingShunting,
                    OperationType.Fixation,
                    OperationType.ShuntingWork,
                    OperationType.Fixation,
                    OperationType.UncouplingShunting
                    )
                );


            var context =
                new OrderRuleBlockContext()
                .RegisterBlock("sub1", sub1)
                .RegisterBlock("subUncouplingFixationShunting", subUncouplingFixationShunting)
                ;
            var director = new Action<IOrderRuleBuilder>(
                x => x
                .BlockRef("sub1")
                .BlockRef("subUncouplingFixationShunting")
                .AddDowntimeOperatin()
                .BlockRef("sub1")
                .BlockRef("subUncouplingFixationShunting")
                .Op(OperationType.CommercialInspection, true)
                .Op(
                    OperationType.Uncoupling,
                    OperationType.ReduceBrake,
                    OperationType.Fixation,
                    OperationType.Departure
                    )
                .End()
                );
            Test(director, expected, context);            
        }
        [Test]
        public void TestPatternPhase2Shunting6()
        {
            //^oescocstoescocsnmdcb$
            var expected = (TrainPatternsCatalog.Default).PatternPhase2Shunting6;

            //o((pe)|(ep))
            var sub1 = new Func<IOrderRuleBuilder, IOrderRuleBuilder>(
                x => x
                .AddShuntingWorkOperation()
                .AddTechServiceOperation()
                );
            //scocs
            var subUncouplingFixationShunting = new Func<IOrderRuleBuilder, IOrderRuleBuilder>(
                x => x.Op(
                    OperationType.UncouplingShunting,
                    OperationType.Fixation,
                    OperationType.ShuntingWork,
                    OperationType.Fixation,
                    OperationType.UncouplingShunting
                    )
                );
            var context = 
                new OrderRuleBlockContext()
                .RegisterBlock("sub1", sub1)
                .RegisterBlock("subUncouplingFixationShunting", subUncouplingFixationShunting)
                ;
            var director = new Action<IOrderRuleBuilder>(
                x => x
                .BlockRef("sub1")
                .BlockRef("subUncouplingFixationShunting")
                .AddDowntimeOperatin()
                .BlockRef("sub1")
                .BlockRef("subUncouplingFixationShunting")

                .Op(OperationType.CommercialInspection, false)
                .Op(
                    OperationType.Uncoupling,
                    OperationType.ReduceBrake,
                    OperationType.Fixation,
                    OperationType.Departure
                    )
                .End()
                );
            Test(director, expected, context);            
        }
        [Test]
        public void TestAnyOrder()
        {
            var b = new OrderRuleRegexBuilder();
            new Action<IOrderRuleBuilder>(
                x => x
                .BeginSerialAnyOrder()
                .Op(OperationType.Arrival)
                .Op(OperationType.Departure)
                .EndGroup()
                .End()
                )(b);
            var b2 = new OrderRuleRegexBuilder();
            b2.AnyOrderByLogicBlocks(x => x.Op(OperationType.Arrival), x => x.Op(OperationType.Departure))
                .End();
            Assert.That(b.Pattern, Is.Not.Null);
            Assert.That(b.Pattern, Is.Not.Empty);
            Assert.That(b.Pattern, Is.EqualTo(b2.Pattern));
        }
        [Test]
        public void TestAnyOrderMore2()
        {
            var b = new OrderRuleRegexBuilder();
            new Action<IOrderRuleBuilder>(
                x => x
                .BeginSerialAnyOrder()
                .Op(OperationType.Arrival)
                .Op(OperationType.Departure)
                .Op(OperationType.Fixation)
                .Op(OperationType.ReduceBrake)
                .EndGroup()
                .End()
                )(b);           
            Assert.That(b.Pattern, Is.Not.Null);
            Assert.That(b.Pattern, Is.Not.Empty);
            var re = new Regex(b.Pattern,RegexOptions.Compiled);
            var good = new[] { "abcd", "dcba", "badc", "dcba" };
            var bad = new[] { "a", "ab", "abc", "abcde", "aaaa", "bbbb", "bb", "ccc" };
            foreach(var item in good)
                Assert.That(re.IsMatch(item), Is.True);
            foreach (var item in bad)
                Assert.That(re.IsMatch(item), Is.False);

        }
        [Test]
        public void TestAnyOrderMore2WithOptional()
        {            
            var model = new OrderRuleModel.SerialAnyOrder(
                OperationType.Arrival,
                OperationType.Departure,
                (OperationType.Fixation,true)
                );
            var pattern = model.ToRegexPattern();            
            var re = new Regex(pattern, RegexOptions.Compiled);
            var good = new[] { "abc", "cba", "bac","ab" };
            var bad = new[] { "a", "aa", "bbb","c","ccc" };
            foreach (var item in good)
                Assert.That(re.IsMatch(item), Is.True);
            foreach (var item in bad)
                Assert.That(re.IsMatch(item), Is.False);

        }
        [Test]
        public void TestAnyOrderZero()
        {
            var b = new OrderRuleRegexBuilder(addBeginEndSymbols:false);
            new Action<IOrderRuleBuilder>(
                x => x
                .BeginSerialAnyOrder(true)
                .Op(OperationType.Arrival)
                .EndGroup()
                .End()
                )(b);
            Assert.That(b.Pattern, Is.EqualTo("(a)?"));
        }
        [Test]
        public void TestAnyOrderOne()
        {
            var b = new OrderRuleRegexBuilder();
            new Action<IOrderRuleBuilder>(
                x => x
                .BeginSerialAnyOrder()
                .EndGroup()
                .End()
                )(b);
            Assert.That(b.Pattern, Is.EqualTo("^$"));
        }

        [Test]
        public void TestCyclicBlocks()
        {
            var b = new OrderRuleCyclicBlockValidator(
               new OrderRuleBlockContext()
               .RegisterBlock("A", x=>x.BlockRef("B"))
               .RegisterBlock("B",x=>x.BlockRef("A"))
               );
            new Action<IOrderRuleBuilder>(
                x => x
                .BlockRef("A")
                .End()
                )(b);
            Assert.That(b.IsValid, Is.False);
        }
        [Test]
        public void TestCyclicBlocksNotActive()
        {
            var b = new OrderRuleCyclicBlockValidator(
               new OrderRuleBlockContext()
               .RegisterBlock("A", x => x.BlockRef("B",false))
               .RegisterBlock("B", x => x.BlockRef("A"))
               );
            new Action<IOrderRuleBuilder>(
                x => x
                .BlockRef("A")
                .End()
                )(b);
            Assert.That(b.IsValid, Is.True);
        }
        [Test]
        public void TestCyclicBlocksNoRefs()
        {
            var b = new OrderRuleCyclicBlockValidator(
               new OrderRuleBlockContext()
               .RegisterBlock("A", x => x.BlockRef("B"))
               .RegisterBlock("B", x => x.BlockRef("C"))
               .RegisterBlock("C", x => x.Op(OperationType.Arrival))
               );
            new Action<IOrderRuleBuilder>(
                x => x
                .BlockRef("A")
                .End()
                )(b);
            Assert.That(b.IsValid, Is.True);
        }
        [Test]
        public void TestOr()
        {            
            const string expected = "^(a|b?)?$";

            var builder =
            new OrderRuleRegexBuilder()
            .BeginOrGroup(true)
            .AddArrivalOperation()
            .AddDepartureOperation(true)
            .EndGroup()
            .End()
            as OrderRuleRegexBuilder;
            Assert.That(builder.Pattern, Is.EqualTo(expected));


            var model =new OrderRuleModel.Or(
                true,
                OperationType.Arrival,
                (OperationType.Departure,true)
                );


            
            Assert.That(model.ToRegexPattern(), Is.EqualTo(expected));
        }
        [Test]
        public void TestJsonContext()
        {

            var context = new OrderRuleBlockContext().RegisterBlock("test", new OrderRuleModel.Serial());
            

            var json = JsonSerializer.Serialize(context);
            Assert.That(string.IsNullOrEmpty(json), Is.False);
            var restored = JsonSerializer.Deserialize<OrderRuleBlockContext>(json);
            Assert.DoesNotThrow(()=> restored.Invoke(new OrderRuleRegexBuilder(),"test"));

        }
        [Test]
        public void TestJsonAndNewtonsowft()
        {
           
           
            var model = TrainPatternsCatalog.Default;
            var nsjson = Newtonsoft.Json.JsonConvert.SerializeObject(model);            
            var json = JsonSerializer.Serialize(model);
            var jsonModel = JsonSerializer.Deserialize<TrainPatternsCatalog>(json);
            var jsonModelJson = JsonSerializer.Serialize(jsonModel);
            Assert.That(jsonModelJson, Is.EqualTo(json));


            var nsModel = Newtonsoft.Json.JsonConvert.DeserializeObject<TrainPatternsCatalog>(nsjson);
            var nsModel2 = Newtonsoft.Json.JsonConvert.DeserializeObject<TrainPatternsCatalog>(json);

            

            var jsonAfterNs = JsonSerializer.Serialize(nsModel);

            





            Assert.That(json, Is.EqualTo(jsonAfterNs));
        }
        [Test]
        public void TestJsonWithEmptySerial()
        {
            var b = new OrderRuleJsonFormat.Builder();
            new OrderRuleJsonFormat.Director(new Serial(), b).Compute();
            Assert.That(b.Result, Is.Not.Null);
        }
        [Test]
        public void TestNotActive()
        {
            var expected = "^(a|b)((ab)|(ba))$";
            Group serial,or, anyOrder;
            var model = serial = new Serial(
                or = new Or(
                    Arrival, Departure
                    ),
                anyOrder = new SerialAnyOrder(
                    Arrival, Departure
                    )
                );

            var orig = model.Clone();
            Assert.That(orig.ToRegexPattern(), Is.EqualTo(expected));
            Assert.That(model.ToRegexPattern(), Is.EqualTo(orig.ToRegexPattern()));

            var scope = new[]
            {
                (g:serial, expected:"^$"),
                (g:or, expected:"^((ab)|(ba))$"),
                (g:anyOrder, expected:"^(a|b)$"),
            };
            foreach (var item in scope)
            {
                item.g.IsActive = false;
                Test(b => new OrderRuleJsonFormat.Director(model, b).Compute(), item.expected);
                item.g.IsActive = true;
            }
        }
    }
}
