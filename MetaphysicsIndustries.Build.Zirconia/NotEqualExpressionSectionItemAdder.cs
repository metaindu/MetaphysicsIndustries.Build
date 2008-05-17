
/*****************************************************************************
 *                                                                           *
 *  NotEqualExpressionSectionItemAdder.cs                                    *
 *  26 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A section item adder for a Not Equal Expression.                         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class NotEqualExpressionSectionItemAdder : ItemAdder<Expression, NotEqualExpression, NotEqualExpressionElement>
    {
        public NotEqualExpressionSectionItemAdder(ICollectionValueManager<Expression> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Not Equal Expression"; }
        }
    }
}




