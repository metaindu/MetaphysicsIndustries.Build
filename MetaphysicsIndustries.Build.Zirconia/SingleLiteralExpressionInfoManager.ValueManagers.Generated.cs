

/*****************************************************************************
 *                                                                           *
 *  SingleLiteralExpressionInfoManager.ValueManagers.Generated.cs            *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   SingleLiteralExpressionInfoManager.                                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class SingleLiteralExpressionInfoManager : ExpressionInfoManager<SingleLiteralExpression>
        , IValueContainer<float, SingleLiteralExpressionInfoManager.ValueDummyType>
    {
        public override string ElementName
        {
            get { return "SingleLiteralExpression"; }
        }
        public override void InitSections(ZirconiaElement<SingleLiteralExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<SingleLiteralExpression> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new PrimitiveSubElement<float>("Value", new ValueManager<float, ValueDummyType>(this)));
        }

        public class ValueDummyType { }

        float IValueContainer<float, SingleLiteralExpressionInfoManager.ValueDummyType>.Value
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


