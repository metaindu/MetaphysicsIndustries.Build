
/*****************************************************************************
 *                                                                           *
 *  StatementListInfoManager.cs                                              *
 *  21 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class StatementListInfoManager : StatementContainerStatementInfoManager<StatementList>
    {
        public StatementListInfoManager()
            : base(new StatementList())
        {
        }
    }
}


