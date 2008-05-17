

/*****************************************************************************
 *                                                                           *
 *  IfStatementInfoManager.ValueManagers.Generated.cs                        *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for IfStatementInfoManager.    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class IfStatementInfoManager : StatementContainerStatementInfoManager<IfStatement>
        , IValueContainer<Expression, IfStatementInfoManager.ConditionDummyType>
    {
        public override string ElementName
        {
            get { return "IfStatement"; }
        }
        public override void InitSections(ZirconiaElement<IfStatement> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<IfStatement> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Condition", new ValueManager<Expression, ConditionDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class ConditionDummyType { }

        Expression IValueContainer<Expression, IfStatementInfoManager.ConditionDummyType>.Value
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


