
/*****************************************************************************
 *                                                                           *
 *  TernaryConditionalExpressionSectionItemAdder.cs                          *
 *  26 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A section item adder for a Ternary Conditional Expression.               *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class TernaryConditionalExpressionSectionItemAdder : ItemAdder<Expression, TernaryConditionalExpression, TernaryConditionalExpressionElement>
    {
        public TernaryConditionalExpressionSectionItemAdder(ICollectionValueManager<Expression> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Ternary Conditional Expression"; }
        }
    }
}




