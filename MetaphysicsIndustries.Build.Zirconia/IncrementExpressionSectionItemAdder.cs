
/*****************************************************************************
 *                                                                           *
 *  IncrementExpressionSectionItemAdder.cs                                   *
 *  26 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A section item adder for an Increment Expression.                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class IncrementExpressionSectionItemAdder : ItemAdder<Expression, IncrementExpression, IncrementExpressionElement>
    {
        public IncrementExpressionSectionItemAdder(ICollectionValueManager<Expression> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Increment Expression"; }
        }
    }
}




