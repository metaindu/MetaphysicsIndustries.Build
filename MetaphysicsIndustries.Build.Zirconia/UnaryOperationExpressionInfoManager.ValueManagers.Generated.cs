

/*****************************************************************************
 *                                                                           *
 *  UnaryOperationExpressionInfoManager.ValueManagers.Generated.cs           *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   UnaryOperationExpressionInfoManager<T>.                                 *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class UnaryOperationExpressionInfoManager<T> : ExpressionInfoManager<T>
        , IValueContainer<Expression, UnaryOperationExpressionInfoManager<T>.OperandDummyType>
        where T : UnaryOperationExpression
    {
        public override string ElementName
        {
            get { return "UnaryOperationExpression<T>"; }
        }
        public override void InitSections(ZirconiaElement<T> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<T> elem)
        {
            base.InitSubElements(elem);

            AddSubElementForOperand(elem);
        }
        protected virtual void AddSubElementForOperand(ZirconiaElement<T> elem)
        {
            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Operand", new ValueManager<Expression, OperandDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class OperandDummyType { }

        Expression IValueContainer<Expression, UnaryOperationExpressionInfoManager<T>.OperandDummyType>.Value
        {
            get
            {
                return ProjectElement.Operand;
            }
            set
            {
                ProjectElement.Operand = value;
            }
        }
    }
}


