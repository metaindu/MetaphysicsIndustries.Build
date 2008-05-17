

/*****************************************************************************
 *                                                                           *
 *  NewExpressionInfoManager.ValueManagers.Generated.cs                      *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for NewExpressionInfoManager.  *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class NewExpressionInfoManager : ExpressionInfoManager<NewExpression>
        , IValueContainer<Type, NewExpressionInfoManager.TypeDummyType>
        , IValueContainer<Expression, NewExpressionInfoManager.ConstructorArgumentDummyType>
    {
        public override string ElementName
        {
            get { return "NewExpression"; }
        }
        public override void InitSections(ZirconiaElement<NewExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<NewExpression> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<Type>("Type", new ValueManager<Type, TypeDummyType>(this), new TypeMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<Expression>("ConstructorArgument", new ValueManager<Expression, ConstructorArgumentDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class TypeDummyType { }
        public class ConstructorArgumentDummyType { }

        Type IValueContainer<Type, NewExpressionInfoManager.TypeDummyType>.Value
        {
            get
            {
                return ProjectElement.Type;
            }
            set
            {
                ProjectElement.Type = value;
            }
        }
        Expression IValueContainer<Expression, NewExpressionInfoManager.ConstructorArgumentDummyType>.Value
        {
            get
            {
                return ProjectElement.ConstructorArgument;
            }
            set
            {
                ProjectElement.ConstructorArgument = value;
            }
        }
    }
}


