
/*****************************************************************************
 *                                                                           *
 *  BitshiftRightAssignmentExpressionSectionItemAdder.cs                     *
 *  26 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A section item adder for a Bitshift Right Assignment Expression.         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class BitshiftRightAssignmentExpressionSectionItemAdder : ItemAdder<Expression, BitshiftRightAssignmentExpression, BitshiftRightAssignmentExpressionElement>
    {
        public BitshiftRightAssignmentExpressionSectionItemAdder(ICollectionValueManager<Expression> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Bitshift Right Assignment Expression"; }
        }
    }
}




