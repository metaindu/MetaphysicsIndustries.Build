

/*****************************************************************************
 *                                                                           *
 *  StatementContainerStatementElement.ValueManagers.Generated.cs            *
 *  26 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 16 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   StatementContainerStatementElement<T>.                                  *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class StatementContainerStatementElement<T> : StatementElementBase<T>
        , ICollectionContainer<Statement, StatementContainerStatementElement<T>.StatementsDummyType>
        where T : StatementContainerStatement
    {
        protected override void InitSections()
        {
            base.InitSections();

            Sections.Add(new StatementElementSection(new CollectionValueManager<Statement, StatementsDummyType>(this)));
        }

        protected override void InitSubElements()
        {
            base.InitSubElements();

        }

        public class StatementsDummyType { }

        ICollection<Statement> ICollectionContainer<Statement, StatementContainerStatementElement<T>.StatementsDummyType>.Collection
        {
            get
            {
                return ProjectElement.Statements;
            }
        }
    }
}


