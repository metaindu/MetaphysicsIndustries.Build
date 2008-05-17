

/*****************************************************************************
 *                                                                           *
 *  BinaryOperationExpressionElement.cs                                      *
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
    public abstract partial class BinaryOperationExpressionElement<T> : ExpressionElement<T>
        where T : BinaryOperationExpression
    {
        public BinaryOperationExpressionElement(T projectElement)
            : base(projectElement)
        {
        }

        protected abstract string InternalHeader { get; }

        public override string Header
        {
            get { return InternalHeader + "  " + ProjectElement.Symbol; }
        }
    }
}


