

/*****************************************************************************
 *                                                                           *
 *  NewArrayExpressionInfoManager.ValueManagers.Generated.cs                 *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   NewArrayExpressionInfoManager.                                          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class NewArrayExpressionInfoManager : ExpressionInfoManager<NewArrayExpression>
        , IValueContainer<Type, NewArrayExpressionInfoManager.ElementTypeDummyType>
        , IValueContainer<Expression, NewArrayExpressionInfoManager.LengthDummyType>
    {
        public override string ElementName
        {
            get { return "NewArrayExpression"; }
        }
        public override void InitSections(ZirconiaElement<NewArrayExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<NewArrayExpression> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<Type>("ElementType", new ValueManager<Type, ElementTypeDummyType>(this), new TypeMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Length", new ValueManager<Expression, LengthDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class ElementTypeDummyType { }
        public class LengthDummyType { }

        Type IValueContainer<Type, NewArrayExpressionInfoManager.ElementTypeDummyType>.Value
        {
            get
            {
                return ProjectElement.ElementType;
            }
            set
            {
                ProjectElement.ElementType = value;
            }
        }
        Expression IValueContainer<Expression, NewArrayExpressionInfoManager.LengthDummyType>.Value
        {
            get
            {
                return ProjectElement.Length;
            }
            set
            {
                ProjectElement.Length = value;
            }
        }
    }
}


