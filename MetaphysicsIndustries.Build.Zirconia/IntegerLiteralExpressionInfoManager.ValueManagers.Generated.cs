

/*****************************************************************************
 *                                                                           *
 *  IntegerLiteralExpressionInfoManager.ValueManagers.Generated.cs           *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   IntegerLiteralExpressionInfoManager.                                    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class IntegerLiteralExpressionInfoManager : ExpressionInfoManager<IntegerLiteralExpression>
        , IValueContainer<long, IntegerLiteralExpressionInfoManager.ValueDummyType>
    {
        public override string ElementName
        {
            get { return "IntegerLiteralExpression"; }
        }
        public override void InitSections(ZirconiaElement<IntegerLiteralExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<IntegerLiteralExpression> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new PrimitiveSubElement<long>("Value", new ValueManager<long, ValueDummyType>(this)));
        }

        public class ValueDummyType { }

        long IValueContainer<long, IntegerLiteralExpressionInfoManager.ValueDummyType>.Value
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
    }
}


