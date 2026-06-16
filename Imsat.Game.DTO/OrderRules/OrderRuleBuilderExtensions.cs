using System;


namespace Imsat.Game.DTO.OrderRules
{
    public static class OrderRuleBuilderExtensions
    {
        public static IOrderRuleBuilder And(this IOrderRuleBuilder builder, params Func<IOrderRuleBuilder, IOrderRuleBuilder>[] items)
            => And(builder, false, items);
        public static IOrderRuleBuilder And(this IOrderRuleBuilder builder, bool optional, params Func<IOrderRuleBuilder, IOrderRuleBuilder>[] items)
        {
            builder.BeginSerial(optional);
            foreach (var item in items)
                item(builder);
            return builder.EndGroup();
        }
        public static IOrderRuleBuilder Or(this IOrderRuleBuilder builder, params Func<IOrderRuleBuilder, IOrderRuleBuilder>[] items)
            => Or(builder, false, items);
        public static IOrderRuleBuilder Or(this IOrderRuleBuilder builder, bool optional, params Func<IOrderRuleBuilder, IOrderRuleBuilder>[] items)
        {
            builder.BeginOrGroup(optional);
            foreach (var item in items)
                item(builder);
            return builder.EndGroup();
        }
        //public static IOrderRuleBuilder Block(this IOrderRuleBuilder builder, Func<IOrderRuleBuilder, IOrderRuleBuilder> block)
        //    => block(builder);



        public static IOrderRuleBuilder Op(this IOrderRuleBuilder builder, params OperationType[] operations)
        {
            foreach(var operation in operations)
                builder.Op(operation);
            return builder;
        }
        public static IOrderRuleBuilder AddArrivalOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.Arrival, optional);
        public static IOrderRuleBuilder AddDepartureOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.Departure, optional);
        public static IOrderRuleBuilder AddFixationOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.Fixation, optional);
        public static IOrderRuleBuilder AddReduceBrakeOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.ReduceBrake, optional);
        public static IOrderRuleBuilder AddTechServiceOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.TechService, optional);
        public static IOrderRuleBuilder AddLocoCrewArrivalOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.LocoCrewArrival, optional);
        public static IOrderRuleBuilder AddChangingCrewOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.ChangingCrew, optional);
        public static IOrderRuleBuilder AddLocomotiveTechServiceOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.LocomotiveTechService, optional);
        public static IOrderRuleBuilder AddSnowplowOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.Snowplow, optional);
        public static IOrderRuleBuilder AddTechServicePathOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.TechServicePath, optional);
        public static IOrderRuleBuilder AddTrainMarkOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.TrainMark, optional);
        public static IOrderRuleBuilder AddUncouplingOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.Uncoupling, optional);
        public static IOrderRuleBuilder AddCommercialInspectionOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.CommercialInspection, optional);
        public static IOrderRuleBuilder AddShuntingWorkOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.ShuntingWork, optional);
        public static IOrderRuleBuilder AddAcceptanceAndDeliveryOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.AcceptanceAndDelivery, optional);
        public static IOrderRuleBuilder AddUnloadingOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.Unloading, optional);
        public static IOrderRuleBuilder AddLoadingOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.Loading, optional);
        public static IOrderRuleBuilder AddUncouplingShuntingOperation(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.UncouplingShunting, optional);
        public static IOrderRuleBuilder AddDowntimeOperatin(this IOrderRuleBuilder builder, bool optional=false)=>
            builder.Op(OperationType.Downtime, optional);                
        
        public static IOrderRuleBuilder AnyOrderOperations(this IOrderRuleBuilder builder, OperationType a, OperationType b, bool optional = false)
        {
            return builder.BeginSerialAnyOrder(optional)
                .Op(a)
                .Op(b)
                .EndGroup();
        }
        private static IOrderRuleBuilder Exec(this IOrderRuleBuilder builder, Func<IOrderRuleBuilder,IOrderRuleBuilder> sub)
        =>sub(builder);
                 
        public static IOrderRuleBuilder AnyOrderByLogicBlocks(this IOrderRuleBuilder builder, Func<IOrderRuleBuilder, IOrderRuleBuilder> a, Func<IOrderRuleBuilder, IOrderRuleBuilder> b, bool optional = false)
        {
            return builder                
                .BeginOrGroup(optional)
                .BeginSerial()
                .Exec(a)
                .Exec(b)
                .EndGroup()
                .BeginSerial()
                .Exec(b)
                .Exec(a)
                .EndGroup()
                .EndGroup();
        }
    }

}
