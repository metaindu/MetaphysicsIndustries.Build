

/*****************************************************************************
 *                                                                           *
 *  IfStatementElement.ValueManagers.Generated.cs                            *
 *  15 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 16 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for IfStatementElement.        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class IfStatementElement : StatementContainerStatementElement<IfStatement>
        , IValueContainer<Expression, IfStatementElement.ConditionDummyType>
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

        Expression IValueContainer<Expression, IfStatementElement.ConditionDummyType>.Value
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


