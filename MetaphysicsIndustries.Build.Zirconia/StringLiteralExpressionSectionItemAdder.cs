
/*****************************************************************************
 *                                                                           *
 *  StringLiteralExpressionSectionItemAdder.cs                               *
 *  26 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A section item adder for a String Literal Expression.                    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class StringLiteralExpressionSectionItemAdder : ItemAdder<Expression, StringLiteralExpression, StringLiteralExpressionElement>
    {
        public StringLiteralExpressionSectionItemAdder(ICollectionValueManager<Expression> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "String Literal Expression"; }
        }
    }
}




