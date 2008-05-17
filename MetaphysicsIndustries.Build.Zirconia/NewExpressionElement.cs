
/*****************************************************************************
 *                                                                           *
 *  NewExpression.cs                                                         *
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
    public partial class NewExpressionElement : ExpressionElement<NewExpression>
    {
        public NewExpressionElement()
            : this(new NewExpression())
        {
        }

        public NewExpressionElement(NewExpression projectElement)
            : base(projectElement)
        {
        }

        public override string Header
        {
            get { return "New Expression"; }
        }
    }
}


