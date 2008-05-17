

/*****************************************************************************
 *                                                                           *
 *  ValueTypeInfoManager.ValueManagers.Generated.cs                          *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for ValueTypeInfoManager.      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ValueTypeInfoManager : TypeInfoManager<Build.ValueType>
    {
        public override string ElementName
        {
            get { return "ValueType"; }
        }
        public override void InitSections(ZirconiaElement<Build.ValueType> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<Build.ValueType> elem)
        {
            base.InitSubElements(elem);

        }
        protected override void AddSubElementForBaseClass(ZirconiaElement<Build.ValueType> elem)
        {
        }
        protected override void AddSubElementForIsSealed(ZirconiaElement<Build.ValueType> elem)
        {
        }


    }
}


