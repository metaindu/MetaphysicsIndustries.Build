

/*****************************************************************************
 *                                                                           *
 *  DoubleLiteralExpressionInfoManager.ValueManagers.Generated.cs            *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   DoubleLiteralExpressionInfoManager.                                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class DoubleLiteralExpressionInfoManager : ExpressionInfoManager<DoubleLiteralExpression>
        , IValueContainer<double, DoubleLiteralExpressionInfoManager.ValueDummyType>
    {
        public override string ElementName
        {
            get { return "DoubleLiteralExpression"; }
        }
        public override void InitSections(ZirconiaElement<DoubleLiteralExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<DoubleLiteralExpression> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new PrimitiveSubElement<double>("Value", new ValueManager<double, ValueDummyType>(this)));
        }

        public class ValueDummyType { }

        double IValueContainer<double, DoubleLiteralExpressionInfoManager.ValueDummyType>.Value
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


