

/*****************************************************************************
 *                                                                           *
 *  CharLiteralExpressionInfoManager.ValueManagers.Generated.cs              *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   CharLiteralExpressionInfoManager.                                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class CharLiteralExpressionInfoManager : ExpressionInfoManager<CharLiteralExpression>
        , IValueContainer<char, CharLiteralExpressionInfoManager.ValueDummyType>
    {
        public override string ElementName
        {
            get { return "CharLiteralExpression"; }
        }
        public override void InitSections(ZirconiaElement<CharLiteralExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<CharLiteralExpression> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new PrimitiveSubElement<char>("Value", new ValueManager<char, ValueDummyType>(this)));
        }

        public class ValueDummyType { }

        char IValueContainer<char, CharLiteralExpressionInfoManager.ValueDummyType>.Value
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


