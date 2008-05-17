
/*****************************************************************************
 *                                                                           *
 *  NotEqualExpression.cs                                                    *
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
    public partial class NotEqualExpressionElement : BinaryOperationExpressionElement<NotEqualExpression>
    {
        public NotEqualExpressionElement()
            : this(new NotEqualExpression())
        {
        }

        public NotEqualExpressionElement(NotEqualExpression projectElement)
            : base(projectElement)
        {
        }

        protected override string InternalHeader
        {
            get { return "Not Equal"; }
        }
    }
}


