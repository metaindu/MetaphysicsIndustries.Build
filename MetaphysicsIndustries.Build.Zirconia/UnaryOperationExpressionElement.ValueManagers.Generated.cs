

/*****************************************************************************
 *                                                                           *
 *  UnaryOperationExpressionElement.ValueManagers.Generated.cs               *
 *  25 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 16 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   UnaryOperationExpressionElement<T>.                                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class UnaryOperationExpressionElement<T> : ExpressionElement<T>
        , IValueContainer<Expression, UnaryOperationExpressionElement<T>.OperandDummyType>
        where T : UnaryOperationExpression
    {
        protected override void InitSections()
        {
            base.InitSections();

        }

        protected override void InitSubElements()
        {
            base.InitSubElements();

            AddSubElementForOperand();
        }
        protected virtual void AddSubElementForOperand()
        {
            SubElements.Add(new ZirconiaSubElement<Expression>("Operand", new ValueManager<Expression, OperandDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class OperandDummyType { }

        Expression IValueContainer<Expression, UnaryOperationExpressionElement<T>.OperandDummyType>.Value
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


