//
// ZirconiaControl.CalcNodeType.cs
//

using System;
//using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.Shell.Interop;
//using MetaphysicsIndustries.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Resources;

namespace MetaphysicsIndustries.Build.Zirconia
{
    /// <summary>
    /// Extension of a RichTextBox
    /// </summary>
    public partial class ZirconiaControl : UserControl
    {
        public NodeType CalcNodeType(TreeNode n)
        {
            while (n != null && n.Tag == null)
            {
                n = n.Parent;
            }
            if (n == null)
            {
                Debug.Fail("Unknown NodeType");
                return NodeType.Unknown;
            }

            object tag = n.Tag;
            if (tag is PropertyRepWrapperBase) { tag = (tag as PropertyRepWrapperBase).ParentObject; }

			System.Type tt = tag.GetType();
			if (tt == typeof(MetaphysicsIndustries.Build.Automator)) return NodeType.Automator;
			if (tt == typeof(MetaphysicsIndustries.Build.BaseClassInheritance)) return NodeType.BaseClassInheritance;
			if (tt == typeof(MetaphysicsIndustries.Build.Class)) return NodeType.Class;
			if (tt == typeof(MetaphysicsIndustries.Build.CodeFile)) return NodeType.CodeFile;
			if (tt == typeof(MetaphysicsIndustries.Build.CodeRegion)) return NodeType.CodeRegion;
			if (tt == typeof(MetaphysicsIndustries.Build.Constructor)) return NodeType.Constructor;
			if (tt == typeof(MetaphysicsIndustries.Build.Event)) return NodeType.Event;
			if (tt == typeof(MetaphysicsIndustries.Build.EventAccessor)) return NodeType.EventAccessor;
			if (tt == typeof(MetaphysicsIndustries.Build.Field)) return NodeType.Field;
			if (tt == typeof(MetaphysicsIndustries.Build.HeaderFile)) return NodeType.HeaderFile;
			if (tt == typeof(MetaphysicsIndustries.Build.HeaderInclude)) return NodeType.HeaderInclude;
			if (tt == typeof(MetaphysicsIndustries.Build.Type)) return NodeType.Type;
			if (tt == typeof(MetaphysicsIndustries.Build.Interface)) return NodeType.Interface;
			if (tt == typeof(MetaphysicsIndustries.Build.InterfaceInheritance)) return NodeType.InterfaceInheritance;
			if (tt == typeof(MetaphysicsIndustries.Build.Interlinking)) return NodeType.Interlinking;
			if (tt == typeof(MetaphysicsIndustries.Build.Interrelation)) return NodeType.Interrelation;
			if (tt == typeof(MetaphysicsIndustries.Build.Method)) return NodeType.Method;
			if (tt == typeof(MetaphysicsIndustries.Build.Namespace)) return NodeType.Namespace;
			if (tt == typeof(MetaphysicsIndustries.Build.LocalVar)) return NodeType.LocalVar;
			if (tt == typeof(MetaphysicsIndustries.Build.Parameter)) return NodeType.Parameter;
			if (tt == typeof(MetaphysicsIndustries.Build.Project)) return NodeType.Project;
			if (tt == typeof(MetaphysicsIndustries.Build.Property)) return NodeType.Property;
			if (tt == typeof(MetaphysicsIndustries.Build.PropertyAccessor)) return NodeType.PropertyAccessor;
			if (tt == typeof(MetaphysicsIndustries.Build.SourceFile)) return NodeType.SourceFile;
			if (tt == typeof(MetaphysicsIndustries.Build.Statement)) return NodeType.Statement;
			if (tt == typeof(MetaphysicsIndustries.Build.StaticConstructor)) return NodeType.StaticConstructor;
			if (tt == typeof(MetaphysicsIndustries.Build.DoWhileStatement)) return NodeType.DoWhileStatement;
			if (tt == typeof(MetaphysicsIndustries.Build.ExpressionStatement)) return NodeType.ExpressionStatement;
			if (tt == typeof(MetaphysicsIndustries.Build.ForeachStatement)) return NodeType.ForeachStatement;
			if (tt == typeof(MetaphysicsIndustries.Build.ForStatement)) return NodeType.ForStatement;
			if (tt == typeof(MetaphysicsIndustries.Build.IfStatement)) return NodeType.IfStatement;
			if (tt == typeof(MetaphysicsIndustries.Build.NopStatement)) return NodeType.NopStatement;
			if (tt == typeof(MetaphysicsIndustries.Build.WhileStatement)) return NodeType.WhileStatement;
			if (tt == typeof(MetaphysicsIndustries.Build.StatementList)) return NodeType.StatementList;
			if (tt == typeof(MetaphysicsIndustries.Build.ReturnStatement)) return NodeType.ReturnStatement;
			if (tt == typeof(MetaphysicsIndustries.Build.ArrayElementAccessExpression)) return NodeType.ArrayElementAccessExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.BooleanLiteralExpression)) return NodeType.BooleanLiteralExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.CharLiteralExpression)) return NodeType.CharLiteralExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.DoubleLiteralExpression)) return NodeType.DoubleLiteralExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.EventAccessExpression)) return NodeType.EventAccessExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.FieldAccessExpression)) return NodeType.FieldAccessExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.IntegerLiteralExpression)) return NodeType.IntegerLiteralExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.MethodCallExpression)) return NodeType.MethodCallExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.LocalVarAccessExpression)) return NodeType.LocalVarAccessExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.ParameterAccessExpression)) return NodeType.ParameterAccessExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.PropertyAccessExpression)) return NodeType.PropertyAccessExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.SingleLiteralExpression)) return NodeType.SingleLiteralExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.StringLiteralExpression)) return NodeType.StringLiteralExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.TernaryConditionalExpression)) return NodeType.TernaryConditionalExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.ThisExpression)) return NodeType.ThisExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.ValueExpression)) return NodeType.ValueExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.BinaryOperationExpression)) return NodeType.BinaryOperationExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.UnaryOperationExpression)) return NodeType.UnaryOperationExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.NullExpression)) return NodeType.NullExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.AdditionAssignmentExpression)) return NodeType.AdditionAssignmentExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.AdditionExpression)) return NodeType.AdditionExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.AssignmentExpression)) return NodeType.AssignmentExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.BitshiftLeftAssignmentExpression)) return NodeType.BitshiftLeftAssignmentExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.BitshiftLeftExpression)) return NodeType.BitshiftLeftExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.BitshiftRightAssignmentExpression)) return NodeType.BitshiftRightAssignmentExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.BitshiftRightExpression)) return NodeType.BitshiftRightExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.BitwiseAndAssignmentExpression)) return NodeType.BitwiseAndAssignmentExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.BitwiseAndExpression)) return NodeType.BitwiseAndExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.BitwiseOrAssignmentExpression)) return NodeType.BitwiseOrAssignmentExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.BitwiseOrExpression)) return NodeType.BitwiseOrExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.BitwiseXorAssignmentExpression)) return NodeType.BitwiseXorAssignmentExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.BitwiseXorExpression)) return NodeType.BitwiseXorExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.DivisionAssignmentExpression)) return NodeType.DivisionAssignmentExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.DivisionExpression)) return NodeType.DivisionExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.EqualExpression)) return NodeType.EqualExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.GreaterOrEqualExpression)) return NodeType.GreaterOrEqualExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.GreaterThanExpression)) return NodeType.GreaterThanExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.LessOrEqualExpression)) return NodeType.LessOrEqualExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.LessThanExpression)) return NodeType.LessThanExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.LogicalAndExpression)) return NodeType.LogicalAndExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.LogicalOrExpression)) return NodeType.LogicalOrExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.ModAssignmentExpression)) return NodeType.ModAssignmentExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.ModExpression)) return NodeType.ModExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.MultiplicationAssignmentExpression)) return NodeType.MultiplicationAssignmentExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.MultiplicationExpression)) return NodeType.MultiplicationExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.NotEqualExpression)) return NodeType.NotEqualExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.SubtractionAssignmentExpression)) return NodeType.SubtractionAssignmentExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.SubtractionExpression)) return NodeType.SubtractionExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.BitwiseNotExpression)) return NodeType.BitwiseNotExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.LogicalNotExpression)) return NodeType.LogicalNotExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.TypeOfExpression)) return NodeType.TypeOfExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.IncrementExpression)) return NodeType.IncrementExpression;
			if (tt == typeof(MetaphysicsIndustries.Build.DecrementExpression)) return NodeType.DecrementExpression;
			if (tt == typeof(ClassWrapper)) return NodeType.Class;
			if (tt == typeof(ConstructorWrapper)) return NodeType.Constructor;
			if (tt == typeof(EventWrapper)) return NodeType.Event;
			if (tt == typeof(EventAccessorWrapper)) return NodeType.EventAccessor;
			if (tt == typeof(FieldWrapper)) return NodeType.Field;
			if (tt == typeof(InterfaceWrapper)) return NodeType.Interface;
			if (tt == typeof(MethodWrapper)) return NodeType.Method;
			if (tt == typeof(NamespaceWrapper)) return NodeType.Namespace;
			if (tt == typeof(LocalVarWrapper)) return NodeType.LocalVar;
			if (tt == typeof(ParameterWrapper)) return NodeType.Parameter;
			if (tt == typeof(PropertyWrapper)) return NodeType.Property;
			if (tt == typeof(PropertyAccessorWrapper)) return NodeType.PropertyAccessor;
			if (tt == typeof(StaticConstructorWrapper)) return NodeType.StaticConstructor;
			if (tt == typeof(TypeWrapper)) return NodeType.Type;
			if (tt == typeof(DoWhileStatementWrapper)) return NodeType.DoWhileStatement;
			if (tt == typeof(ExpressionStatementWrapper)) return NodeType.ExpressionStatement;
			if (tt == typeof(ForeachStatementWrapper)) return NodeType.ForeachStatement;
			if (tt == typeof(ForStatementWrapper)) return NodeType.ForStatement;
			if (tt == typeof(IfStatementWrapper)) return NodeType.IfStatement;
			if (tt == typeof(NopStatementWrapper)) return NodeType.NopStatement;
			if (tt == typeof(WhileStatementWrapper)) return NodeType.WhileStatement;
			if (tt == typeof(StatementListWrapper)) return NodeType.StatementList;
			if (tt == typeof(ReturnStatementWrapper)) return NodeType.ReturnStatement;
			if (tt == typeof(ArrayElementAccessExpressionWrapper)) return NodeType.ArrayElementAccessExpression;
			if (tt == typeof(BinaryOperationExpressionWrapper)) return NodeType.BinaryOperationExpression;
			if (tt == typeof(BooleanLiteralExpressionWrapper)) return NodeType.BooleanLiteralExpression;
			if (tt == typeof(CharLiteralExpressionWrapper)) return NodeType.CharLiteralExpression;
			if (tt == typeof(DoubleLiteralExpressionWrapper)) return NodeType.DoubleLiteralExpression;
			if (tt == typeof(EventAccessExpressionWrapper)) return NodeType.EventAccessExpression;
			if (tt == typeof(FieldAccessExpressionWrapper)) return NodeType.FieldAccessExpression;
			if (tt == typeof(IntegerLiteralExpressionWrapper)) return NodeType.IntegerLiteralExpression;
			if (tt == typeof(MethodCallExpressionWrapper)) return NodeType.MethodCallExpression;
			if (tt == typeof(LocalVarAccessExpressionWrapper)) return NodeType.LocalVarAccessExpression;
			if (tt == typeof(ParameterAccessExpressionWrapper)) return NodeType.ParameterAccessExpression;
			if (tt == typeof(PropertyAccessExpressionWrapper)) return NodeType.PropertyAccessExpression;
			if (tt == typeof(SingleLiteralExpressionWrapper)) return NodeType.SingleLiteralExpression;
			if (tt == typeof(StringLiteralExpressionWrapper)) return NodeType.StringLiteralExpression;
			if (tt == typeof(TernaryConditionalExpressionWrapper)) return NodeType.TernaryConditionalExpression;
			if (tt == typeof(ThisExpressionWrapper)) return NodeType.ThisExpression;
			if (tt == typeof(ValueExpressionWrapper)) return NodeType.ValueExpression;
			if (tt == typeof(UnaryOperationExpressionWrapper)) return NodeType.UnaryOperationExpression;
			if (tt == typeof(NullExpressionWrapper)) return NodeType.NullExpression;
			if (tt == typeof(AdditionAssignmentExpressionWrapper)) return NodeType.AdditionAssignmentExpression;
			if (tt == typeof(AdditionExpressionWrapper)) return NodeType.AdditionExpression;
			if (tt == typeof(AssignmentExpressionWrapper)) return NodeType.AssignmentExpression;
			if (tt == typeof(BitshiftLeftAssignmentExpressionWrapper)) return NodeType.BitshiftLeftAssignmentExpression;
			if (tt == typeof(BitshiftLeftExpressionWrapper)) return NodeType.BitshiftLeftExpression;
			if (tt == typeof(BitshiftRightAssignmentExpressionWrapper)) return NodeType.BitshiftRightAssignmentExpression;
			if (tt == typeof(BitshiftRightExpressionWrapper)) return NodeType.BitshiftRightExpression;
			if (tt == typeof(BitwiseAndAssignmentExpressionWrapper)) return NodeType.BitwiseAndAssignmentExpression;
			if (tt == typeof(BitwiseAndExpressionWrapper)) return NodeType.BitwiseAndExpression;
			if (tt == typeof(BitwiseOrAssignmentExpressionWrapper)) return NodeType.BitwiseOrAssignmentExpression;
			if (tt == typeof(BitwiseOrExpressionWrapper)) return NodeType.BitwiseOrExpression;
			if (tt == typeof(BitwiseXorAssignmentExpressionWrapper)) return NodeType.BitwiseXorAssignmentExpression;
			if (tt == typeof(BitwiseXorExpressionWrapper)) return NodeType.BitwiseXorExpression;
			if (tt == typeof(DivisionAssignmentExpressionWrapper)) return NodeType.DivisionAssignmentExpression;
			if (tt == typeof(DivisionExpressionWrapper)) return NodeType.DivisionExpression;
			if (tt == typeof(EqualExpressionWrapper)) return NodeType.EqualExpression;
			if (tt == typeof(GreaterOrEqualExpressionWrapper)) return NodeType.GreaterOrEqualExpression;
			if (tt == typeof(GreaterThanExpressionWrapper)) return NodeType.GreaterThanExpression;
			if (tt == typeof(LessOrEqualExpressionWrapper)) return NodeType.LessOrEqualExpression;
			if (tt == typeof(LessThanExpressionWrapper)) return NodeType.LessThanExpression;
			if (tt == typeof(LogicalAndExpressionWrapper)) return NodeType.LogicalAndExpression;
			if (tt == typeof(LogicalOrExpressionWrapper)) return NodeType.LogicalOrExpression;
			if (tt == typeof(ModAssignmentExpressionWrapper)) return NodeType.ModAssignmentExpression;
			if (tt == typeof(ModExpressionWrapper)) return NodeType.ModExpression;
			if (tt == typeof(MultiplicationAssignmentExpressionWrapper)) return NodeType.MultiplicationAssignmentExpression;
			if (tt == typeof(MultiplicationExpressionWrapper)) return NodeType.MultiplicationExpression;
			if (tt == typeof(NotEqualExpressionWrapper)) return NodeType.NotEqualExpression;
			if (tt == typeof(SubtractionAssignmentExpressionWrapper)) return NodeType.SubtractionAssignmentExpression;
			if (tt == typeof(SubtractionExpressionWrapper)) return NodeType.SubtractionExpression;
			if (tt == typeof(BitwiseNotExpressionWrapper)) return NodeType.BitwiseNotExpression;
			if (tt == typeof(LogicalNotExpressionWrapper)) return NodeType.LogicalNotExpression;
			if (tt == typeof(TypeOfExpressionWrapper)) return NodeType.TypeOfExpression;
			if (tt == typeof(IncrementExpressionWrapper)) return NodeType.IncrementExpression;
			if (tt == typeof(DecrementExpressionWrapper)) return NodeType.DecrementExpression;
			if (tt == typeof(InterlinkingWrapper)) return NodeType.Interlinking;

            Debug.Fail("Unknown NodeType");
            return NodeType.Unknown;
        }
    }
}




