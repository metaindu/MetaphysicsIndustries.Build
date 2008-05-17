

/*****************************************************************************
 *                                                                           *
 *  ReturnStatementInfoManager.ValueManagers.Generated.cs                    *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   ReturnStatementInfoManager.                                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ReturnStatementInfoManager : StatementInfoManager<ReturnStatement>
        , IValueContainer<Expression, ReturnStatementInfoManager.ValueDummyType>
    {
        public override string ElementName
        {
            get { return "ReturnStatement"; }
        }
        public override void InitSections(ZirconiaElement<ReturnStatement> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<ReturnStatement> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Value", new ValueManager<Expression, ValueDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class ValueDummyType { }

        Expression IValueContainer<Expression, ReturnStatementInfoManager.ValueDummyType>.Value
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
    }
}


