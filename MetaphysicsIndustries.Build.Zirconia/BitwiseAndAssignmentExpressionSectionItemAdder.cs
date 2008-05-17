
/*****************************************************************************
 *                                                                           *
 *  BitwiseAndAssignmentExpressionSectionItemAdder.cs                        *
 *  26 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A section item adder for a Bitwise And Assignment Expression.            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class BitwiseAndAssignmentExpressionSectionItemAdder : ItemAdder<Expression, BitwiseAndAssignmentExpression, BitwiseAndAssignmentExpressionElement>
    {
        public BitwiseAndAssignmentExpressionSectionItemAdder(ICollectionValueManager<Expression> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Bitwise And Assignment Expression"; }
        }
    }
}




