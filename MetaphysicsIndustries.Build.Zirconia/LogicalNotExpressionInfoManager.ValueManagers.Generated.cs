

/*****************************************************************************
 *                                                                           *
 *  LogicalNotExpressionInfoManager.ValueManagers.Generated.cs               *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   LogicalNotExpressionInfoManager.                                        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class LogicalNotExpressionInfoManager : UnaryOperationExpressionInfoManager<LogicalNotExpression>
    {
        public override string ElementName
        {
            get { return "LogicalNotExpression"; }
        }
        public override void InitSections(ZirconiaElement<LogicalNotExpression> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<LogicalNotExpression> elem)
        {
            base.InitSubElements(elem);

        }


    }
}


