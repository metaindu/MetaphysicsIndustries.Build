
/*****************************************************************************
 *                                                                           *
 *  TernaryConditionalExpression.cs                                          *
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
    public partial class TernaryConditionalExpressionElement : ExpressionElement<TernaryConditionalExpression>
    {
        public TernaryConditionalExpressionElement()
            : this(new TernaryConditionalExpression(), new TernaryConditionalExpressionInfoManager(new TernaryConditionalExpression()))
        {
        }

        public TernaryConditionalExpressionElement(TernaryConditionalExpression projectElement, InfoManager<TernaryConditionalExpression> infoManager)
            : base(projectElement, infoManager)
        {
        }

        public override string Header
        {
            get { return "Ternary Conditional Expression"; }
        }
    }
}


