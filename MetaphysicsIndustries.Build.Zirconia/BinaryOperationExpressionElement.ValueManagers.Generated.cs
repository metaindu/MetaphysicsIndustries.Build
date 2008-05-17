

/*****************************************************************************
 *                                                                           *
 *  BinaryOperationExpressionElement.ValueManagers.Generated.cs              *
 *  25 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 16 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   BinaryOperationExpressionElement<T>.                                    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class BinaryOperationExpressionElement<T> : ExpressionElement<T>
        , IValueContainer<Expression, BinaryOperationExpressionElement<T>.LeftOperandDummyType>
        , IValueContainer<Expression, BinaryOperationExpressionElement<T>.RightOperandDummyType>
        where T : BinaryOperationExpression
    {
        protected override void InitSections()
        {
            base.InitSections();

        }

        protected override void InitSubElements()
        {
            base.InitSubElements();

            AddSubElementForLeftOperand();
            AddSubElementForRightOperand();
        }
        protected virtual void AddSubElementForLeftOperand()
        {
            SubElements.Add(new ZirconiaSubElement<Expression>("LeftOperand", new ValueManager<Expression, LeftOperandDummyType>(this), new ExpressionMenuItemSource()));
        }
        protected virtual void AddSubElementForRightOperand()
        {
            SubElements.Add(new ZirconiaSubElement<Expression>("RightOperand", new ValueManager<Expression, RightOperandDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class LeftOperandDummyType { }
        public class RightOperandDummyType { }

        Expression IValueContainer<Expression, BinaryOperationExpressionElement<T>.LeftOperandDummyType>.Value
        {
            get
            {
                return ProjectElement.LeftOperand;
            }
            set
            {
                ProjectElement.LeftOperand = value;
            }
        }
        Expression IValueContainer<Expression, BinaryOperationExpressionElement<T>.RightOperandDummyType>.Value
        {
            get
            {
                return ProjectElement.RightOperand;
            }
            set
            {
                ProjectElement.RightOperand = value;
            }
        }
    }
}


