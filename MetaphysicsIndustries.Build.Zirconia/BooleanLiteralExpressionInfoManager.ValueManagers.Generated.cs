

/*****************************************************************************
 *                                                                           *
 *  BooleanLiteralExpressionInfoManager.ValueManagers.Generated.cs           *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   BooleanLiteralExpressionInfoManager.                                    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class BooleanLiteralExpressionInfoManager : ExpressionInfoManager<BooleanLiteralExpression>
        , IValueContainer<bool, BooleanLiteralExpressionInfoManager.ValueDummyType>
    {
        public override string ElementName
        {
            get { return "BooleanLiteralExpression"; }
        }
        public override void InitSections(ZirconiaElement<BooleanLiteralExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<BooleanLiteralExpression> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new BooleanSubElement("Value", new ValueManager<bool, ValueDummyType>(this)));
        }

        public class ValueDummyType { }

        bool IValueContainer<bool, BooleanLiteralExpressionInfoManager.ValueDummyType>.Value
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


