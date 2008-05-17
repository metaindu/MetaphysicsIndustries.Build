

/*****************************************************************************
 *                                                                           *
 *  StringLiteralExpressionInfoManager.ValueManagers.Generated.cs            *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   StringLiteralExpressionInfoManager.                                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class StringLiteralExpressionInfoManager : ExpressionInfoManager<StringLiteralExpression>
        , IValueContainer<string, StringLiteralExpressionInfoManager.ValueDummyType>
    {
        public override string ElementName
        {
            get { return "StringLiteralExpression"; }
        }
        public override void InitSections(ZirconiaElement<StringLiteralExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<StringLiteralExpression> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new StringSubElement("Value", new ValueManager<string, ValueDummyType>(this)));
        }

        public class ValueDummyType { }

        string IValueContainer<string, StringLiteralExpressionInfoManager.ValueDummyType>.Value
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


