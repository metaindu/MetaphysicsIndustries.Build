using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ExpressionMenuItemSource : MenuItemSource<Expression>
    {
        public override MenuItem[] GetMenuItems(IConnectionManager connectionManager)
            //IValueManager<Expression> valueManager)
        {

            List<MenuItem> list = new List<MenuItem>();
            list.Add(new ElementMenuItem<Expression, AdditionAssignmentExpression, AdditionAssignmentExpressionInfoManager>("AdditionAssignmentExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, AdditionExpression, AdditionExpressionInfoManager>("AdditionExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, ArrayElementAccessExpression, ArrayElementAccessExpressionInfoManager>("ArrayElementAccessExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, AssignmentExpression, AssignmentExpressionInfoManager>("AssignmentExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, BitshiftLeftAssignmentExpression, BitshiftLeftAssignmentExpressionInfoManager>("BitshiftLeftAssignmentExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, BitshiftLeftExpression, BitshiftLeftExpressionInfoManager>("BitshiftLeftExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, BitshiftRightAssignmentExpression, BitshiftRightAssignmentExpressionInfoManager>("BitshiftRightAssignmentExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, BitshiftRightExpression, BitshiftRightExpressionInfoManager>("BitshiftRightExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, BitwiseAndAssignmentExpression, BitwiseAndAssignmentExpressionInfoManager>("BitwiseAndAssignmentExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, BitwiseAndExpression, BitwiseAndExpressionInfoManager>("BitwiseAndExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, BitwiseNotExpression, BitwiseNotExpressionInfoManager>("BitwiseNotExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, BitwiseOrAssignmentExpression, BitwiseOrAssignmentExpressionInfoManager>("BitwiseOrAssignmentExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, BitwiseOrExpression, BitwiseOrExpressionInfoManager>("BitwiseOrExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, BitwiseXorAssignmentExpression, BitwiseXorAssignmentExpressionInfoManager>("BitwiseXorAssignmentExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, BitwiseXorExpression, BitwiseXorExpressionInfoManager>("BitwiseXorExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, BooleanLiteralExpression, BooleanLiteralExpressionInfoManager>("BooleanLiteralExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, CharLiteralExpression, CharLiteralExpressionInfoManager>("CharLiteralExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, DecrementExpression, DecrementExpressionInfoManager>("DecrementExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, DivisionAssignmentExpression, DivisionAssignmentExpressionInfoManager>("DivisionAssignmentExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, DivisionExpression, DivisionExpressionInfoManager>("DivisionExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, DoubleLiteralExpression, DoubleLiteralExpressionInfoManager>("DoubleLiteralExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, EqualExpression, EqualExpressionInfoManager>("EqualExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, EventAccessExpression, EventAccessExpressionInfoManager>("EventAccessExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, FieldAccessExpression, FieldAccessExpressionInfoManager>("FieldAccessExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, GreaterOrEqualExpression, GreaterOrEqualExpressionInfoManager>("GreaterOrEqualExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, GreaterThanExpression, GreaterThanExpressionInfoManager>("GreaterThanExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, IncrementExpression, IncrementExpressionInfoManager>("IncrementExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, IntegerLiteralExpression, IntegerLiteralExpressionInfoManager>("IntegerLiteralExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, LessOrEqualExpression, LessOrEqualExpressionInfoManager>("LessOrEqualExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, LessThanExpression, LessThanExpressionInfoManager>("LessThanExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, LocalVarAccessExpression, LocalVarAccessExpressionInfoManager>("LocalVarAccessExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, LogicalAndExpression, LogicalAndExpressionInfoManager>("LogicalAndExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, LogicalNotExpression, LogicalNotExpressionInfoManager>("LogicalNotExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, LogicalOrExpression, LogicalOrExpressionInfoManager>("LogicalOrExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, MethodCallExpression, MethodCallExpressionInfoManager>("MethodCallExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, ModAssignmentExpression, ModAssignmentExpressionInfoManager>("ModAssignmentExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, ModExpression, ModExpressionInfoManager>("ModExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, MultiplicationAssignmentExpression, MultiplicationAssignmentExpressionInfoManager>("MultiplicationAssignmentExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, MultiplicationExpression, MultiplicationExpressionInfoManager>("MultiplicationExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, NewArrayExpression, NewArrayExpressionInfoManager>("NewArrayExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, NewExpression, NewExpressionInfoManager>("NewExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, NotEqualExpression, NotEqualExpressionInfoManager>("NotEqualExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, NullExpression, NullExpressionInfoManager>("NullExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, ParameterAccessExpression, ParameterAccessExpressionInfoManager>("ParameterAccessExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, PropertyAccessExpression, PropertyAccessExpressionInfoManager>("PropertyAccessExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, SingleLiteralExpression, SingleLiteralExpressionInfoManager>("SingleLiteralExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, StringLiteralExpression, StringLiteralExpressionInfoManager>("StringLiteralExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, SubtractionAssignmentExpression, SubtractionAssignmentExpressionInfoManager>("SubtractionAssignmentExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, SubtractionExpression, SubtractionExpressionInfoManager>("SubtractionExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, TernaryConditionalExpression, TernaryConditionalExpressionInfoManager>("TernaryConditionalExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, ThisExpression, ThisExpressionInfoManager>("ThisExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, TypeOfExpression, TypeOfExpressionInfoManager>("TypeOfExpression", connectionManager));
            list.Add(new ElementMenuItem<Expression, ValueExpression, ValueExpressionInfoManager>("ValueExpression", connectionManager));
            return list.ToArray();
        }
    }
}
