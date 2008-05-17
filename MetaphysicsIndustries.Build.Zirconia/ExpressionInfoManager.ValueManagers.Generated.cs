

/*****************************************************************************
 *                                                                           *
 *  ExpressionInfoManager.ValueManagers.Generated.cs                         *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for ExpressionInfoManager<T>.  *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class ExpressionInfoManager<T> : InfoManager<T>
        where T : Expression
    {
        public override string ElementName
        {
            get { return "Expression<T>"; }
        }
        public override void InitSections(ZirconiaElement<T> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<T> elem)
        {
            base.InitSubElements(elem);

        }


    }
}


