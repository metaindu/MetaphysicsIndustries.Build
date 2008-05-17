

/*****************************************************************************
 *                                                                           *
 *  ForeachStatementInfoManager.ValueManagers.Generated.cs                   *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   ForeachStatementInfoManager.                                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ForeachStatementInfoManager : LoopStatementInfoManager<ForeachStatement>
        , IValueContainer<LocalVar, ForeachStatementInfoManager.VariableDummyType>
        , IValueContainer<Expression, ForeachStatementInfoManager.CollectionDummyType>
    {
        public override string ElementName
        {
            get { return "ForeachStatement"; }
        }
        public override void InitSections(ZirconiaElement<ForeachStatement> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<ForeachStatement> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<LocalVar>("Local Variable", new ValueManager<LocalVar, VariableDummyType>(this), new LocalVarMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<Expression>("Collection", new ValueManager<Expression, CollectionDummyType>(this), new ExpressionMenuItemSource()));
        }

        public class VariableDummyType { }
        public class CollectionDummyType { }

        LocalVar IValueContainer<LocalVar, ForeachStatementInfoManager.VariableDummyType>.Value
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
        Expression IValueContainer<Expression, ForeachStatementInfoManager.CollectionDummyType>.Value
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


