

/*****************************************************************************
 *                                                                           *
 *  MethodCallExpressionInfoManager.ValueManagers.Generated.cs               *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   MethodCallExpressionInfoManager.                                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class MethodCallExpressionInfoManager : ExpressionInfoManager<MethodCallExpression>
        , IValueContainer<Expression, MethodCallExpressionInfoManager.ValueDummyType>
        , IValueContainer<Method, MethodCallExpressionInfoManager.MemberMethodDummyType>
        , IValueContainer<Expression, MethodCallExpressionInfoManager.Arg0DummyType>
        , IValueContainer<Expression, MethodCallExpressionInfoManager.Arg1DummyType>
    {
        public override string ElementName
        {
            get { return "MethodCallExpression"; }
        }
        public override void InitSections(ZirconiaElement<MethodCallExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<MethodCallExpression> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Value", new ValueManager<Expression, ValueDummyType>(this), new ExpressionMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<Method>("MemberMethod", new ValueManager<Method, MemberMethodDummyType>(this), new MethodMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Arg0", new ValueManager<Expression, Arg0DummyType>(this), new ExpressionMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Arg1", new ValueManager<Expression, Arg1DummyType>(this), new ExpressionMenuItemSource()));
        }

        public class ValueDummyType { }
        public class MemberMethodDummyType { }
        public class Arg0DummyType { }
        public class Arg1DummyType { }

        Expression IValueContainer<Expression, MethodCallExpressionInfoManager.ValueDummyType>.Value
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
        Method IValueContainer<Method, MethodCallExpressionInfoManager.MemberMethodDummyType>.Value
        {
            get
            {
                return ProjectElement.MemberMethod;
            }
            set
            {
                ProjectElement.MemberMethod = value;
            }
        }
        Expression IValueContainer<Expression, MethodCallExpressionInfoManager.Arg0DummyType>.Value
        {
            get
            {
                return ProjectElement.Arg0;
            }
            set
            {
                ProjectElement.Arg0 = value;
            }
        }
        Expression IValueContainer<Expression, MethodCallExpressionInfoManager.Arg1DummyType>.Value
        {
            get
            {
                return ProjectElement.Arg1;
            }
            set
            {
                ProjectElement.Arg1 = value;
            }
        }
    }
}


