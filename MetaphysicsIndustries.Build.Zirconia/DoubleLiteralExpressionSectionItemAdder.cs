
/*****************************************************************************
 *                                                                           *
 *  DoubleLiteralExpressionSectionItemAdder.cs                               *
 *  26 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A section item adder for a Double Literal Expression.                    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class DoubleLiteralExpressionSectionItemAdder : ItemAdder<Expression, DoubleLiteralExpression, DoubleLiteralExpressionElement>
    {
        public DoubleLiteralExpressionSectionItemAdder(ICollectionValueManager<Expression> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Double Literal Expression"; }
        }
    }
}




