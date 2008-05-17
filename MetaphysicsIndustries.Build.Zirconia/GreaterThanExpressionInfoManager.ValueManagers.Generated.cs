

/*****************************************************************************
 *                                                                           *
 *  GreaterThanExpressionInfoManager.ValueManagers.Generated.cs              *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   GreaterThanExpressionInfoManager.                                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class GreaterThanExpressionInfoManager : BinaryOperationExpressionInfoManager<GreaterThanExpression>
    {
        public override string ElementName
        {
            get { return "GreaterThanExpression"; }
        }
        public override void InitSections(ZirconiaElement<GreaterThanExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<GreaterThanExpression> elem)
        {
            base.InitSubElements(elem);

        }


    }
}


