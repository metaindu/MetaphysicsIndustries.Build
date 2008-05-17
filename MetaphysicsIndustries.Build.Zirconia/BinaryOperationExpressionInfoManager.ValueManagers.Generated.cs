

/*****************************************************************************
 *                                                                           *
 *  BinaryOperationExpressionInfoManager.ValueManagers.Generated.cs          *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   BinaryOperationExpressionInfoManager<T>.                                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class BinaryOperationExpressionInfoManager<T> : ExpressionInfoManager<T>
        , IValueContainer<Expression, BinaryOperationExpressionInfoManager<T>.LeftOperandDummyType>
        , IValueContainer<Expression, BinaryOperationExpressionInfoManager<T>.RightOperandDummyType>
        where T : BinaryOperationExpression
    {
        public override string ElementName
        {
            get { return "BinaryOperationExpression<T>"; }
        }
        public override void InitSections(ZirconiaElement<T> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<T> elem)
        {
            base.InitSubElements(elem);

            AddSubElementForLeftOperand(elem);
            AddSubElementForRightOperand(elem);
        }
        protected virtual void AddSubElementForLeftOperand(ZirconiaElement<T> elem)
        {
            elem.SubElements.Add(new ZirconiaSubElement<Expression>("LeftOperand", new ValueManager<Expression, LeftOperandDummyType>(this), new ExpressionMenuItemSource()));
        }
        protected virtual void AddSubElementForRightOperand(ZirconiaElement<T> elem)
        {
            elem.SubElements.Add(new ZirconiaSubElement<Expression>("RightOperand", new ValueManager<Expression, RightOperandDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class LeftOperandDummyType { }
        public class RightOperandDummyType { }

        Expression IValueContainer<Expression, BinaryOperationExpressionInfoManager<T>.LeftOperandDummyType>.Value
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
        Expression IValueContainer<Expression, BinaryOperationExpressionInfoManager<T>.RightOperandDummyType>.Value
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


