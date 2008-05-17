
/*****************************************************************************
 *                                                                           *
 *  NewExpressionSectionItemAdder.cs                                         *
 *  26 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A section item adder for a New Expression.                               *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class NewExpressionSectionItemAdder : ItemAdder<Expression, NewExpression, NewExpressionElement>
    {
        public NewExpressionSectionItemAdder(ICollectionValueManager<Expression> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "New Expression"; }
        }
    }
}




