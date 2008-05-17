
/*****************************************************************************
 *                                                                           *
 *  ValueExpressionSectionItemAdder.cs                                       *
 *  26 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A section item adder for a Value Expression.                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ValueExpressionSectionItemAdder : ItemAdder<Expression, ValueExpression, ValueExpressionElement>
    {
        public ValueExpressionSectionItemAdder(ICollectionValueManager<Expression> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Value Expression"; }
        }
    }
}




