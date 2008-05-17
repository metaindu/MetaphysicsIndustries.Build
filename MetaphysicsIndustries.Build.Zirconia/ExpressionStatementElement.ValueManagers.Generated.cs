

/*****************************************************************************
 *                                                                           *
 *  ExpressionStatementElement.ValueManagers.Generated.cs                    *
 *  15 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 16 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   ExpressionStatementElement.                                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ExpressionStatementElement : StatementElementBase<ExpressionStatement>
        , IValueContainer<Expression, ExpressionStatementElement.ExpressionDummyType>
    {
        protected override void InitSections()
        {
            base.InitSections();

        }

        protected override void InitSubElements()
        {
            base.InitSubElements();

            SubElements.Add(new ZirconiaSubElement<Expression>("Expression", new ValueManager<Expression, ExpressionDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class ExpressionDummyType { }

        Expression IValueContainer<Expression, ExpressionStatementElement.ExpressionDummyType>.Value
        {
            get
            {
                return ProjectElement.Expression;
            }
            set
            {
                ProjectElement.Expression = value;
            }
        }
    }
}


