
/*****************************************************************************
 *                                                                           *
 *  BitwiseXorAssignmentExpressionSectionItemAdder.cs                        *
 *  26 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A section item adder for a Bitwise Xor Assignment Expression.            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class BitwiseXorAssignmentExpressionSectionItemAdder : ItemAdder<Expression, BitwiseXorAssignmentExpression, BitwiseXorAssignmentExpressionElement>
    {
        public BitwiseXorAssignmentExpressionSectionItemAdder(ICollectionValueManager<Expression> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Bitwise Xor Assignment Expression"; }
        }
    }
}




