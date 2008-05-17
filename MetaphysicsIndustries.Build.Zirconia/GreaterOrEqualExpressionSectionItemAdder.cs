
/*****************************************************************************
 *                                                                           *
 *  GreaterOrEqualExpressionSectionItemAdder.cs                              *
 *  26 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A section item adder for a Greater Or Equal Expression.                  *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class GreaterOrEqualExpressionSectionItemAdder : ItemAdder<Expression, GreaterOrEqualExpression, GreaterOrEqualExpressionElement>
    {
        public GreaterOrEqualExpressionSectionItemAdder(ICollectionValueManager<Expression> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Greater Or Equal Expression"; }
        }
    }
}




