

/*****************************************************************************
 *                                                                           *
 *  TernaryConditionalExpressionInfoManager.ValueManagers.Generated.cs       *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   TernaryConditionalExpressionInfoManager.                                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class TernaryConditionalExpressionInfoManager : ExpressionInfoManager<TernaryConditionalExpression>
        , IValueContainer<Expression, TernaryConditionalExpressionInfoManager.ConditionalDummyType>
        , IValueContainer<Expression, TernaryConditionalExpressionInfoManager.TrueExpressionDummyType>
        , IValueContainer<Expression, TernaryConditionalExpressionInfoManager.FalseExpressionDummyType>
    {
        public override string ElementName
        {
            get { return "TernaryConditionalExpression"; }
        }
        public override void InitSections(ZirconiaElement<TernaryConditionalExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<TernaryConditionalExpression> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Conditional", new ValueManager<Expression, ConditionalDummyType>(this), new ExpressionMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<Expression>("TrueExpression", new ValueManager<Expression, TrueExpressionDummyType>(this), new ExpressionMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<Expression>("FalseExpression", new ValueManager<Expression, FalseExpressionDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class ConditionalDummyType { }
        public class TrueExpressionDummyType { }
        public class FalseExpressionDummyType { }

        Expression IValueContainer<Expression, TernaryConditionalExpressionInfoManager.ConditionalDummyType>.Value
        {
            get
            {
                return ProjectElement.Conditional;
            }
            set
            {
                ProjectElement.Conditional = value;
            }
        }
        Expression IValueContainer<Expression, TernaryConditionalExpressionInfoManager.TrueExpressionDummyType>.Value
        {
            get
            {
                return ProjectElement.TrueExpression;
            }
            set
            {
                ProjectElement.TrueExpression = value;
            }
        }
        Expression IValueContainer<Expression, TernaryConditionalExpressionInfoManager.FalseExpressionDummyType>.Value
        {
            get
            {
                return ProjectElement.FalseExpression;
            }
            set
            {
                ProjectElement.FalseExpression = value;
            }
        }
    }
}


