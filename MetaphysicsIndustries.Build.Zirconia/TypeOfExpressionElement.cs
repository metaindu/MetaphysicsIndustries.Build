
/*****************************************************************************
 *                                                                           *
 *  TypeOfExpression.cs                                                      *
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
    public partial class TypeOfExpressionElement : UnaryOperationExpressionElement<TypeOfExpression>
    {
        public TypeOfExpressionElement()
            : this(new TypeOfExpression())
        {
        }

        public TypeOfExpressionElement(TypeOfExpression projectElement)
            : base(projectElement)
        {
        }

        protected override string InternalHeader
        {
            get { return "Type Of"; }
        }
    }
}


