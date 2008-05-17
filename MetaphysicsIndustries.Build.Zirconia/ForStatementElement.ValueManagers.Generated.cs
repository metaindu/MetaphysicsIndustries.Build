

/*****************************************************************************
 *                                                                           *
 *  ForStatementElement.ValueManagers.Generated.cs                           *
 *  15 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 16 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for ForStatementElement.       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ForStatementElement : LoopStatementElement<ForStatement>
        , IValueContainer<Expression, ForStatementElement.InitializationDummyType>
        , IValueContainer<Expression, ForStatementElement.ConditionDummyType>
        , IValueContainer<Expression, ForStatementElement.IterationDummyType>
    {
        protected override void InitSections()
        {
            base.InitSections();

        }

        protected override void InitSubElements()
        {
            base.InitSubElements();

            SubElements.Add(new ZirconiaSubElement<Expression>("Initialization", new ValueManager<Expression, InitializationDummyType>(this), new ExpressionMenuItemSource()));
            SubElements.Add(new ZirconiaSubElement<Expression>("Condition", new ValueManager<Expression, ConditionDummyType>(this), new ExpressionMenuItemSource()));
            SubElements.Add(new ZirconiaSubElement<Expression>("Iteration", new ValueManager<Expression, IterationDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class InitializationDummyType { }
        public class ConditionDummyType { }
        public class IterationDummyType { }

        Expression IValueContainer<Expression, ForStatementElement.InitializationDummyType>.Value
        {
            get
            {
                return ProjectElement.Initialization;
            }
            set
            {
                ProjectElement.Initialization = value;
            }
        }
        Expression IValueContainer<Expression, ForStatementElement.ConditionDummyType>.Value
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
        Expression IValueContainer<Expression, ForStatementElement.IterationDummyType>.Value
        {
            get
            {
                return ProjectElement.Iteration;
            }
            set
            {
                ProjectElement.Iteration = value;
            }
        }
    }
}


