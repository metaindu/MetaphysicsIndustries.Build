

/*****************************************************************************
 *                                                                           *
 *  ArrayElementAccessExpressionInfoManager.ValueManagers.Generated.cs       *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   ArrayElementAccessExpressionInfoManager.                                *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ArrayElementAccessExpressionInfoManager : ExpressionInfoManager<ArrayElementAccessExpression>
        , IValueContainer<Expression, ArrayElementAccessExpressionInfoManager.ValueDummyType>
        , IValueContainer<Expression, ArrayElementAccessExpressionInfoManager.IndexDummyType>
    {
        public override string ElementName
        {
            get { return "ArrayElementAccessExpression"; }
        }
        public override void InitSections(ZirconiaElement<ArrayElementAccessExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<ArrayElementAccessExpression> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Value", new ValueManager<Expression, ValueDummyType>(this), new ExpressionMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Index", new ValueManager<Expression, IndexDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class ValueDummyType { }
        public class IndexDummyType { }

        Expression IValueContainer<Expression, ArrayElementAccessExpressionInfoManager.ValueDummyType>.Value
        {
            get
            {
                return ProjectElement.Value;
            }
            set
            {
                ProjectElement.Value = value;
            }
        }
        Expression IValueContainer<Expression, ArrayElementAccessExpressionInfoManager.IndexDummyType>.Value
        {
            get
            {
                return ProjectElement.Index;
            }
            set
            {
                ProjectElement.Index = value;
            }
        }
    }
}


