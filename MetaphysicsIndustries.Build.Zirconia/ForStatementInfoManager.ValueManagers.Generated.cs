

/*****************************************************************************
 *                                                                           *
 *  ForStatementInfoManager.ValueManagers.Generated.cs                       *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for ForStatementInfoManager.   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ForStatementInfoManager : LoopStatementInfoManager<ForStatement>
        , IValueContainer<Expression, ForStatementInfoManager.InitializationDummyType>
        , IValueContainer<Expression, ForStatementInfoManager.ConditionDummyType>
        , IValueContainer<Expression, ForStatementInfoManager.IterationDummyType>
    {
        public override string ElementName
        {
            get { return "ForStatement"; }
        }
        public override void InitSections(ZirconiaElement<ForStatement> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<ForStatement> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Initialization", new ValueManager<Expression, InitializationDummyType>(this), new ExpressionMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Condition", new ValueManager<Expression, ConditionDummyType>(this), new ExpressionMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Iteration", new ValueManager<Expression, IterationDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class InitializationDummyType { }
        public class ConditionDummyType { }
        public class IterationDummyType { }

        Expression IValueContainer<Expression, ForStatementInfoManager.InitializationDummyType>.Value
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
        Expression IValueContainer<Expression, ForStatementInfoManager.ConditionDummyType>.Value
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
        Expression IValueContainer<Expression, ForStatementInfoManager.IterationDummyType>.Value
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


