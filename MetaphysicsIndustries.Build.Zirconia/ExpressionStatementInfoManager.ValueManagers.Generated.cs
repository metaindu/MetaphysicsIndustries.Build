

/*****************************************************************************
 *                                                                           *
 *  ExpressionStatementInfoManager.ValueManagers.Generated.cs                *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   ExpressionStatementInfoManager.                                         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ExpressionStatementInfoManager : StatementInfoManager<ExpressionStatement>
        , IValueContainer<Expression, ExpressionStatementInfoManager.ExpressionDummyType>
    {
        public override string ElementName
        {
            get { return "ExpressionStatement"; }
        }
        public override void InitSections(ZirconiaElement<ExpressionStatement> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<ExpressionStatement> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Expression", new ValueManager<Expression, ExpressionDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class ExpressionDummyType { }

        Expression IValueContainer<Expression, ExpressionStatementInfoManager.ExpressionDummyType>.Value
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


