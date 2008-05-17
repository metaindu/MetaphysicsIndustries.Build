

/*****************************************************************************
 *                                                                           *
 *  FieldAccessExpressionInfoManager.ValueManagers.Generated.cs              *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   FieldAccessExpressionInfoManager.                                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class FieldAccessExpressionInfoManager : ExpressionInfoManager<FieldAccessExpression>
        , IValueContainer<Expression, FieldAccessExpressionInfoManager.ValueDummyType>
        , IValueContainer<Field, FieldAccessExpressionInfoManager.MemberFieldDummyType>
    {
        public override string ElementName
        {
            get { return "FieldAccessExpression"; }
        }
        public override void InitSections(ZirconiaElement<FieldAccessExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<FieldAccessExpression> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Value", new ValueManager<Expression, ValueDummyType>(this), new ExpressionMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<Field>("MemberField", new ValueManager<Field, MemberFieldDummyType>(this), new FieldMenuItemSource()));
        }

        public class ValueDummyType { }
        public class MemberFieldDummyType { }

        Expression IValueContainer<Expression, FieldAccessExpressionInfoManager.ValueDummyType>.Value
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
        Field IValueContainer<Field, FieldAccessExpressionInfoManager.MemberFieldDummyType>.Value
        {
            get
            {
                return ProjectElement.MemberField;
            }
            set
            {
                ProjectElement.MemberField = value;
            }
        }
    }
}


