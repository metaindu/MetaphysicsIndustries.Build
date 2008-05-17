using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ExpressionElementSection : ElementSection<Expression>
    {
        public ExpressionElementSection(ICollectionValueManager<Expression> valueManager)
            : base(valueManager, new ExpressionMenuItemSource())
        {
        }

        public override string ContentClassName
        {
            get { return "Expression"; }
        }

        //public override ItemAdderBase[] GetMenuItems()
        //{
        //    List<ItemAdderBase> list = new List<ItemAdderBase>(base.GetMenuItems());
        //    list.Add(new AdditionAssignmentExpressionSectionItemAdder(ValueManager));
        //    list.Add(new AdditionExpressionSectionItemAdder(ValueManager));
        //    list.Add(new ArrayElementAccessExpressionSectionItemAdder(ValueManager));
        //    list.Add(new AssignmentExpressionSectionItemAdder(ValueManager));
        //    list.Add(new BitshiftLeftAssignmentExpressionSectionItemAdder(ValueManager));
        //    list.Add(new BitshiftLeftExpressionSectionItemAdder(ValueManager));
        //    list.Add(new BitshiftRightAssignmentExpressionSectionItemAdder(ValueManager));
        //    list.Add(new BitshiftRightExpressionSectionItemAdder(ValueManager));
        //    list.Add(new BitwiseAndAssignmentExpressionSectionItemAdder(ValueManager));
        //    list.Add(new BitwiseAndExpressionSectionItemAdder(ValueManager));
        //    list.Add(new BitwiseNotExpressionSectionItemAdder(ValueManager));
        //    list.Add(new BitwiseOrAssignmentExpressionSectionItemAdder(ValueManager));
        //    list.Add(new BitwiseOrExpressionSectionItemAdder(ValueManager));
        //    list.Add(new BitwiseXorAssignmentExpressionSectionItemAdder(ValueManager));
        //    list.Add(new BitwiseXorExpressionSectionItemAdder(ValueManager));
        //    list.Add(new BooleanLiteralExpressionSectionItemAdder(ValueManager));
        //    list.Add(new CharLiteralExpressionSectionItemAdder(ValueManager));
        //    list.Add(new DecrementExpressionSectionItemAdder(ValueManager));
        //    list.Add(new DivisionAssignmentExpressionSectionItemAdder(ValueManager));
        //    list.Add(new DivisionExpressionSectionItemAdder(ValueManager));
        //    list.Add(new DoubleLiteralExpressionSectionItemAdder(ValueManager));
        //    list.Add(new EqualExpressionSectionItemAdder(ValueManager));
        //    list.Add(new EventAccessExpressionSectionItemAdder(ValueManager));
        //    list.Add(new FieldAccessExpressionSectionItemAdder(ValueManager));
        //    list.Add(new GreaterOrEqualExpressionSectionItemAdder(ValueManager));
        //    list.Add(new GreaterThanExpressionSectionItemAdder(ValueManager));
        //    list.Add(new IncrementExpressionSectionItemAdder(ValueManager));
        //    list.Add(new IntegerLiteralExpressionSectionItemAdder(ValueManager));
        //    list.Add(new LessOrEqualExpressionSectionItemAdder(ValueManager));
        //    list.Add(new LessThanExpressionSectionItemAdder(ValueManager));
        //    list.Add(new LocalVarAccessExpressionSectionItemAdder(ValueManager));
        //    list.Add(new LogicalAndExpressionSectionItemAdder(ValueManager));
        //    list.Add(new LogicalNotExpressionSectionItemAdder(ValueManager));
        //    list.Add(new LogicalOrExpressionSectionItemAdder(ValueManager));
        //    list.Add(new MethodCallExpressionSectionItemAdder(ValueManager));
        //    list.Add(new ModAssignmentExpressionSectionItemAdder(ValueManager));
        //    list.Add(new ModExpressionSectionItemAdder(ValueManager));
        //    list.Add(new MultiplicationAssignmentExpressionSectionItemAdder(ValueManager));
        //    list.Add(new MultiplicationExpressionSectionItemAdder(ValueManager));
        //    list.Add(new NewArrayExpressionSectionItemAdder(ValueManager));
        //    list.Add(new NewExpressionSectionItemAdder(ValueManager));
        //    list.Add(new NotEqualExpressionSectionItemAdder(ValueManager));
        //    list.Add(new NullExpressionSectionItemAdder(ValueManager));
        //    list.Add(new ParameterAccessExpressionSectionItemAdder(ValueManager));
        //    list.Add(new PropertyAccessExpressionSectionItemAdder(ValueManager));
        //    list.Add(new SingleLiteralExpressionSectionItemAdder(ValueManager));
        //    list.Add(new StringLiteralExpressionSectionItemAdder(ValueManager));
        //    list.Add(new SubtractionAssignmentExpressionSectionItemAdder(ValueManager));
        //    list.Add(new SubtractionExpressionSectionItemAdder(ValueManager));
        //    list.Add(new TernaryConditionalExpressionSectionItemAdder(ValueManager));
        //    list.Add(new ThisExpressionSectionItemAdder(ValueManager));
        //    list.Add(new TypeOfExpressionSectionItemAdder(ValueManager));
        //    list.Add(new ValueExpressionSectionItemAdder(ValueManager));
        //    return list.ToArray();
        //}
    }
}
