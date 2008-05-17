
/*****************************************************************************
 *                                                                           *
 *  BooleanLiteralExpression.cs                                              *
 *  25 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class BooleanLiteralExpressionElement : ExpressionElement<BooleanLiteralExpression>
    {
        public BooleanLiteralExpressionElement()
            : this(new BooleanLiteralExpression())
        {
        }

        public BooleanLiteralExpressionElement(BooleanLiteralExpression projectElement)
            : base(projectElement)
        {
        }

        public override string Header
        {
            get { return "Boolean Literal Expression"; }
        }
    }
}


