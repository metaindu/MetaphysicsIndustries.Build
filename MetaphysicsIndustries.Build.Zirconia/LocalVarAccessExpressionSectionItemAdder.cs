
/*****************************************************************************
 *                                                                           *
 *  LocalVarAccessExpressionSectionItemAdder.cs                              *
 *  26 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A section item adder for a Local Var Access Expression.                  *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class LocalVarAccessExpressionSectionItemAdder : ItemAdder<Expression, LocalVarAccessExpression, LocalVarAccessExpressionElement>
    {
        public LocalVarAccessExpressionSectionItemAdder(ICollectionValueManager<Expression> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Local Var Access Expression"; }
        }
    }
}




