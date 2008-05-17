

/*****************************************************************************
 *                                                                           *
 *  PropertyAccessExpressionInfoManager.ValueManagers.Generated.cs           *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   PropertyAccessExpressionInfoManager.                                    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class PropertyAccessExpressionInfoManager : ExpressionInfoManager<PropertyAccessExpression>
        , IValueContainer<Expression, PropertyAccessExpressionInfoManager.ValueDummyType>
        , IValueContainer<Property, PropertyAccessExpressionInfoManager.MemberPropertyDummyType>
    {
        public override string ElementName
        {
            get { return "PropertyAccessExpression"; }
        }
        public override void InitSections(ZirconiaElement<PropertyAccessExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<PropertyAccessExpression> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Value", new ValueManager<Expression, ValueDummyType>(this), new ExpressionMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<Property>("MemberProperty", new ValueManager<Property, MemberPropertyDummyType>(this), new PropertyMenuItemSource()));
        }

        public class ValueDummyType { }
        public class MemberPropertyDummyType { }

        Expression IValueContainer<Expression, PropertyAccessExpressionInfoManager.ValueDummyType>.Value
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
        Property IValueContainer<Property, PropertyAccessExpressionInfoManager.MemberPropertyDummyType>.Value
        {
            get
            {
                return ProjectElement.MemberProperty;
            }
            set
            {
                ProjectElement.MemberProperty = value;
            }
        }
    }
}


