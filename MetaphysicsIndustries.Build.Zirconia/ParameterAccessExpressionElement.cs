
/*****************************************************************************
 *                                                                           *
 *  ParameterAccessExpression.cs                                             *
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
    public partial class ParameterAccessExpressionElement : ExpressionElement<ParameterAccessExpression>
    {
        public ParameterAccessExpressionElement()
            : this(new ParameterAccessExpression())
        {
        }

        public ParameterAccessExpressionElement(ParameterAccessExpression projectElement)
            : base(projectElement)
        {
        }

        public override string Header
        {
            get { return "Parameter Access Expression"; }
        }
    }
}


