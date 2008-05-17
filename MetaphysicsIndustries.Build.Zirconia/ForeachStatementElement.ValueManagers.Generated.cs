

/*****************************************************************************
 *                                                                           *
 *  ForeachStatementElement.ValueManagers.Generated.cs                       *
 *  15 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 16 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for ForeachStatementElement.   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ForeachStatementElement : LoopStatementElement<ForeachStatement>
        , IValueContainer<LocalVar, ForeachStatementElement.VariableDummyType>
        , IValueContainer<Expression, ForeachStatementElement.CollectionDummyType>
    {
        protected override void InitSections()
        {
            base.InitSections();

        }

        protected override void InitSubElements()
        {
            base.InitSubElements();

            SubElements.Add(new ZirconiaSubElement<LocalVar>("Local Variable", new ValueManager<LocalVar, VariableDummyType>(this), new LocalVarMenuItemSource()));
            SubElements.Add(new ZirconiaSubElement<Expression>("Collection", new ValueManager<Expression, CollectionDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class VariableDummyType { }
        public class CollectionDummyType { }

        LocalVar IValueContainer<LocalVar, ForeachStatementElement.VariableDummyType>.Value
        {
            get
            {
                return ProjectElement.Variable;
            }
            set
            {
                ProjectElement.Variable = value;
            }
        }
        Expression IValueContainer<Expression, ForeachStatementElement.CollectionDummyType>.Value
        {
            get
            {
                return ProjectElement.Collection;
            }
            set
            {
                ProjectElement.Collection = value;
            }
        }
    }
}


