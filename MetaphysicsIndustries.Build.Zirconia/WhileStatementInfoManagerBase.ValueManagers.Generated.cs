

/*****************************************************************************
 *                                                                           *
 *  WhileStatementInfoManagerBase.ValueManagers.Generated.cs                 *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   WhileStatementInfoManagerBase<T>.                                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class WhileStatementInfoManagerBase<T> : LoopStatementInfoManager<T>
        , IValueContainer<Expression, WhileStatementInfoManagerBase<T>.ConditionDummyType>
        where T : WhileStatement
    {
        public override string ElementName
        {
            get { return "WhileStatementBase<T>"; }
        }
        public override void InitSections(ZirconiaElement<T> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<T> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Condition", new ValueManager<Expression, ConditionDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class ConditionDummyType { }

        Expression IValueContainer<Expression, WhileStatementInfoManagerBase<T>.ConditionDummyType>.Value
        {
            get
            {
                return ProjectElement.Condition;
            }
            set
            {
                ProjectElement.Condition = value;
            }
        }
    }
}


