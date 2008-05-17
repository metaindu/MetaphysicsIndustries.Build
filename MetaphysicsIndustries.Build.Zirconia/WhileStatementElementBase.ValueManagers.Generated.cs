

/*****************************************************************************
 *                                                                           *
 *  WhileStatementElementBase.ValueManagers.Generated.cs                     *
 *  15 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 16 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   WhileStatementElementBase<T>.                                           *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class WhileStatementElementBase<T> : LoopStatementElement<T>
        , IValueContainer<Expression, WhileStatementElementBase<T>.ConditionDummyType>
        where T : WhileStatement
    {
        protected override void InitSections()
        {
            base.InitSections();

        }

        protected override void InitSubElements()
        {
            base.InitSubElements();

            SubElements.Add(new ZirconiaSubElement<Expression>("Condition", new ValueManager<Expression, ConditionDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class ConditionDummyType { }

        Expression IValueContainer<Expression, WhileStatementElementBase<T>.ConditionDummyType>.Value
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


