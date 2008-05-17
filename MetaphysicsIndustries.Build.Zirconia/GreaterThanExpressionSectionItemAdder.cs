
/*****************************************************************************
 *                                                                           *
 *  GreaterThanExpressionSectionItemAdder.cs                                 *
 *  26 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A section item adder for a Greater Than Expression.                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class GreaterThanExpressionSectionItemAdder : ItemAdder<Expression, GreaterThanExpression, GreaterThanExpressionElement>
    {
        public GreaterThanExpressionSectionItemAdder(ICollectionValueManager<Expression> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Greater Than Expression"; }
        }
    }
}




