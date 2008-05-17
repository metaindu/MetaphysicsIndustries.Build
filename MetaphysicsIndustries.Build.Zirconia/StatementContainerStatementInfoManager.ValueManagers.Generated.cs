

/*****************************************************************************
 *                                                                           *
 *  StatementContainerStatementInfoManager.ValueManagers.Generated.cs        *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   StatementContainerStatementInfoManager<T>.                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class StatementContainerStatementInfoManager<T> : StatementInfoManager<T>
        , ICollectionContainer<Statement, StatementContainerStatementInfoManager<T>.StatementsDummyType>
        where T : StatementContainerStatement
    {
        public override string ElementName
        {
            get { return "StatementContainerStatement<T>"; }
        }
        public override void InitSections(ZirconiaElement<T> elem)
        {
            base.InitSections(elem);

            elem.Sections.Add(new StatementElementSection(new CollectionValueManager<Statement, StatementsDummyType>(this)));
        }

        public override void InitSubElements(ZirconiaElement<T> elem)
        {
            base.InitSubElements(elem);

        }

        public class StatementsDummyType { }

        ICollection<Statement> ICollectionContainer<Statement, StatementContainerStatementInfoManager<T>.StatementsDummyType>.Collection
        {
            get
            {
                return ProjectElement.Statements;
            }
        }
    }
}


