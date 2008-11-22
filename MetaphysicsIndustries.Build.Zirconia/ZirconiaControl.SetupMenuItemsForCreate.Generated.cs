

/*****************************************************************************
 *                                                                           *
 *  ZirconiaControl.SetupMenuItemsForCreate.Generated.cs                     *
 *  25 August 2008                                                           *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 26 August 2008                                           *
 *                                                                           *
 *   A specialized form of the Crystalline control that constructs Build     *
 *   projects.                                                               *
 *                                                                           *
 *****************************************************************************/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MetaphysicsIndustries.Crystalline;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ZirconiaControl : CrystallineControl
    {
        private ToolStripMenuItem _createBinaryOperationExpressionItem = new ToolStripMenuItem("BinaryOperationExpression");
        private ToolStripMenuItem _createExpressionItem = new ToolStripMenuItem("Expression");
        private ToolStripMenuItem _createUnaryOperationExpressionItem = new ToolStripMenuItem("UnaryOperationExpression");
        private ToolStripMenuItem _createStatementItem = new ToolStripMenuItem("Statement");
        private ToolStripMenuItem _createTypeItem = new ToolStripMenuItem("Type");
        private ToolStripMenuItem _createMethodItem = new ToolStripMenuItem("Method");
        private ToolStripMenuItem _createWhileStatementItem = new ToolStripMenuItem("WhileStatement");
        private ToolStripMenuItem _createLoopStatementItem = new ToolStripMenuItem("LoopStatement");
        private ToolStripMenuItem _createStatementContainerStatementItem = new ToolStripMenuItem("StatementContainerStatement");
        private ToolStripMenuItem _createVariableItem = new ToolStripMenuItem("Variable");
        private ToolStripMenuItem _createConstructorItem = new ToolStripMenuItem("Constructor");

        private void SetupMenuItemsForCreate()
        {
            ContextMenuStrip menu = ContextMenuStrip;
            ToolStripMenuItem item;
            ToolStripMenuItem item2;

            item2 = _createItem;

            item = new ToolStripMenuItem("AdditionAssignmentExpression");
            item.Click += new EventHandler(CreateItem_Click<AdditionAssignmentExpression, AdditionAssignmentExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("AdditionExpression");
            item.Click += new EventHandler(CreateItem_Click<AdditionExpression, AdditionExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("ArrayElementAccessExpression");
            item.Click += new EventHandler(CreateItem_Click<ArrayElementAccessExpression, ArrayElementAccessExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("AssignmentExpression");
            item.Click += new EventHandler(CreateItem_Click<AssignmentExpression, AssignmentExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = _createBinaryOperationExpressionItem;
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("BitshiftLeftAssignmentExpression");
            item.Click += new EventHandler(CreateItem_Click<BitshiftLeftAssignmentExpression, BitshiftLeftAssignmentExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("BitshiftLeftExpression");
            item.Click += new EventHandler(CreateItem_Click<BitshiftLeftExpression, BitshiftLeftExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("BitshiftRightAssignmentExpression");
            item.Click += new EventHandler(CreateItem_Click<BitshiftRightAssignmentExpression, BitshiftRightAssignmentExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("BitshiftRightExpression");
            item.Click += new EventHandler(CreateItem_Click<BitshiftRightExpression, BitshiftRightExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("BitwiseAndAssignmentExpression");
            item.Click += new EventHandler(CreateItem_Click<BitwiseAndAssignmentExpression, BitwiseAndAssignmentExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("BitwiseAndExpression");
            item.Click += new EventHandler(CreateItem_Click<BitwiseAndExpression, BitwiseAndExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("BitwiseNotExpression");
            item.Click += new EventHandler(CreateItem_Click<BitwiseNotExpression, BitwiseNotExpressionInfoManager>);
            _createUnaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("BitwiseOrAssignmentExpression");
            item.Click += new EventHandler(CreateItem_Click<BitwiseOrAssignmentExpression, BitwiseOrAssignmentExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("BitwiseOrExpression");
            item.Click += new EventHandler(CreateItem_Click<BitwiseOrExpression, BitwiseOrExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("BitwiseXorAssignmentExpression");
            item.Click += new EventHandler(CreateItem_Click<BitwiseXorAssignmentExpression, BitwiseXorAssignmentExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("BitwiseXorExpression");
            item.Click += new EventHandler(CreateItem_Click<BitwiseXorExpression, BitwiseXorExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("BooleanLiteralExpression");
            item.Click += new EventHandler(CreateItem_Click<BooleanLiteralExpression, BooleanLiteralExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("BreakStatement");
            item.Click += new EventHandler(CreateItem_Click<BreakStatement, BreakStatementInfoManager>);
            _createStatementItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("CharLiteralExpression");
            item.Click += new EventHandler(CreateItem_Click<CharLiteralExpression, CharLiteralExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("Class");
            item.Click += new EventHandler(CreateItem_Click<Class, ClassInfoManager>);
            _createTypeItem.DropDownItems.Add(item);

            item = _createConstructorItem;
            item.Click += new EventHandler(CreateItem_Click<Constructor, ConstructorInfoManager>);
            _createMethodItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("ContinueStatement");
            item.Click += new EventHandler(CreateItem_Click<ContinueStatement, ContinueStatementInfoManager>);
            _createStatementItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("DecrementExpression");
            item.Click += new EventHandler(CreateItem_Click<DecrementExpression, DecrementExpressionInfoManager>);
            _createUnaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("DivisionAssignmentExpression");
            item.Click += new EventHandler(CreateItem_Click<DivisionAssignmentExpression, DivisionAssignmentExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("DivisionExpression");
            item.Click += new EventHandler(CreateItem_Click<DivisionExpression, DivisionExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("DoWhileStatement");
            item.Click += new EventHandler(CreateItem_Click<DoWhileStatement, DoWhileStatementInfoManager>);
            _createWhileStatementItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("DoubleLiteralExpression");
            item.Click += new EventHandler(CreateItem_Click<DoubleLiteralExpression, DoubleLiteralExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("EnumType");
            item.Click += new EventHandler(CreateItem_Click<EnumType, EnumTypeInfoManager>);
            _createTypeItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("EqualExpression");
            item.Click += new EventHandler(CreateItem_Click<EqualExpression, EqualExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("Event");
            item.Click += new EventHandler(CreateItem_Click<Event, EventInfoManager>);
            _createItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("EventAccessExpression");
            item.Click += new EventHandler(CreateItem_Click<EventAccessExpression, EventAccessExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("EventAccessor");
            item.Click += new EventHandler(CreateItem_Click<EventAccessor, EventAccessorInfoManager>);
            _createItem.DropDownItems.Add(item);

            item = _createExpressionItem;
            _createItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("ExpressionStatement");
            item.Click += new EventHandler(CreateItem_Click<ExpressionStatement, ExpressionStatementInfoManager>);
            _createStatementItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("Field");
            item.Click += new EventHandler(CreateItem_Click<Field, FieldInfoManager>);
            _createItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("FieldAccessExpression");
            item.Click += new EventHandler(CreateItem_Click<FieldAccessExpression, FieldAccessExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("ForStatement");
            item.Click += new EventHandler(CreateItem_Click<ForStatement, ForStatementInfoManager>);
            _createLoopStatementItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("ForeachStatement");
            item.Click += new EventHandler(CreateItem_Click<ForeachStatement, ForeachStatementInfoManager>);
            _createLoopStatementItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("GreaterOrEqualExpression");
            item.Click += new EventHandler(CreateItem_Click<GreaterOrEqualExpression, GreaterOrEqualExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("GreaterThanExpression");
            item.Click += new EventHandler(CreateItem_Click<GreaterThanExpression, GreaterThanExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("IfStatement");
            item.Click += new EventHandler(CreateItem_Click<IfStatement, IfStatementInfoManager>);
            _createStatementContainerStatementItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("IncrementExpression");
            item.Click += new EventHandler(CreateItem_Click<IncrementExpression, IncrementExpressionInfoManager>);
            _createUnaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("IntegerLiteralExpression");
            item.Click += new EventHandler(CreateItem_Click<IntegerLiteralExpression, IntegerLiteralExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("Interface");
            item.Click += new EventHandler(CreateItem_Click<Interface, InterfaceInfoManager>);
            _createTypeItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("Interlinking");
            item.Click += new EventHandler(CreateItem_Click<Interlinking, InterlinkingInfoManager>);
            _createItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("LessOrEqualExpression");
            item.Click += new EventHandler(CreateItem_Click<LessOrEqualExpression, LessOrEqualExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("LessThanExpression");
            item.Click += new EventHandler(CreateItem_Click<LessThanExpression, LessThanExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("LocalVar");
            item.Click += new EventHandler(CreateItem_Click<LocalVar, LocalVarInfoManager>);
            _createVariableItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("LocalVarAccessExpression");
            item.Click += new EventHandler(CreateItem_Click<LocalVarAccessExpression, LocalVarAccessExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("LogicalAndExpression");
            item.Click += new EventHandler(CreateItem_Click<LogicalAndExpression, LogicalAndExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("LogicalNotExpression");
            item.Click += new EventHandler(CreateItem_Click<LogicalNotExpression, LogicalNotExpressionInfoManager>);
            _createUnaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("LogicalOrExpression");
            item.Click += new EventHandler(CreateItem_Click<LogicalOrExpression, LogicalOrExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = _createLoopStatementItem;
            _createStatementContainerStatementItem.DropDownItems.Add(item);

            item = _createMethodItem;
            item.Click += new EventHandler(CreateItem_Click<Method, MethodInfoManager>);
            _createItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("MethodCallExpression");
            item.Click += new EventHandler(CreateItem_Click<MethodCallExpression, MethodCallExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("ModAssignmentExpression");
            item.Click += new EventHandler(CreateItem_Click<ModAssignmentExpression, ModAssignmentExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("ModExpression");
            item.Click += new EventHandler(CreateItem_Click<ModExpression, ModExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("MultiplicationAssignmentExpression");
            item.Click += new EventHandler(CreateItem_Click<MultiplicationAssignmentExpression, MultiplicationAssignmentExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("MultiplicationExpression");
            item.Click += new EventHandler(CreateItem_Click<MultiplicationExpression, MultiplicationExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("Namespace");
            item.Click += new EventHandler(CreateItem_Click<Namespace, NamespaceInfoManager>);
            _createItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("NewArrayExpression");
            item.Click += new EventHandler(CreateItem_Click<NewArrayExpression, NewArrayExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("NewExpression");
            item.Click += new EventHandler(CreateItem_Click<NewExpression, NewExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("NopStatement");
            item.Click += new EventHandler(CreateItem_Click<NopStatement, NopStatementInfoManager>);
            _createStatementItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("NotEqualExpression");
            item.Click += new EventHandler(CreateItem_Click<NotEqualExpression, NotEqualExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("NullExpression");
            item.Click += new EventHandler(CreateItem_Click<NullExpression, NullExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("Parameter");
            item.Click += new EventHandler(CreateItem_Click<Parameter, ParameterInfoManager>);
            _createVariableItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("ParameterAccessExpression");
            item.Click += new EventHandler(CreateItem_Click<ParameterAccessExpression, ParameterAccessExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("Property");
            item.Click += new EventHandler(CreateItem_Click<Property, PropertyInfoManager>);
            _createItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("PropertyAccessExpression");
            item.Click += new EventHandler(CreateItem_Click<PropertyAccessExpression, PropertyAccessExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("PropertyAccessor");
            item.Click += new EventHandler(CreateItem_Click<PropertyAccessor, PropertyAccessorInfoManager>);
            _createItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("ReturnStatement");
            item.Click += new EventHandler(CreateItem_Click<ReturnStatement, ReturnStatementInfoManager>);
            _createStatementItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("SingleLiteralExpression");
            item.Click += new EventHandler(CreateItem_Click<SingleLiteralExpression, SingleLiteralExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = _createStatementItem;
            _createItem.DropDownItems.Add(item);

            item = _createStatementContainerStatementItem;
            _createStatementItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("StatementList");
            item.Click += new EventHandler(CreateItem_Click<StatementList, StatementListInfoManager>);
            _createStatementContainerStatementItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("StaticConstructor");
            item.Click += new EventHandler(CreateItem_Click<StaticConstructor, StaticConstructorInfoManager>);
            _createConstructorItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("StringLiteralExpression");
            item.Click += new EventHandler(CreateItem_Click<StringLiteralExpression, StringLiteralExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("SubtractionAssignmentExpression");
            item.Click += new EventHandler(CreateItem_Click<SubtractionAssignmentExpression, SubtractionAssignmentExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("SubtractionExpression");
            item.Click += new EventHandler(CreateItem_Click<SubtractionExpression, SubtractionExpressionInfoManager>);
            _createBinaryOperationExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("TernaryConditionalExpression");
            item.Click += new EventHandler(CreateItem_Click<TernaryConditionalExpression, TernaryConditionalExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("ThisExpression");
            item.Click += new EventHandler(CreateItem_Click<ThisExpression, ThisExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = _createTypeItem;
            _createItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("TypeOfExpression");
            item.Click += new EventHandler(CreateItem_Click<TypeOfExpression, TypeOfExpressionInfoManager>);
            _createUnaryOperationExpressionItem.DropDownItems.Add(item);

            item = _createUnaryOperationExpressionItem;
            _createExpressionItem.DropDownItems.Add(item);

            item = new ToolStripMenuItem("ValueExpression");
            item.Click += new EventHandler(CreateItem_Click<ValueExpression, ValueExpressionInfoManager>);
            _createExpressionItem.DropDownItems.Add(item);

            item = _createVariableItem;
            _createItem.DropDownItems.Add(item);

            item = _createWhileStatementItem;
            item.Click += new EventHandler(CreateItem_Click<WhileStatement, WhileStatementInfoManager>);
            _createLoopStatementItem.DropDownItems.Add(item);
        }
    }
}


