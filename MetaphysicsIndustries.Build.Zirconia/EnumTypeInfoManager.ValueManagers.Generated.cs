

/*****************************************************************************
 *                                                                           *
 *  EnumTypeInfoManager.ValueManagers.Generated.cs                           *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for EnumTypeInfoManager.       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class EnumTypeInfoManager : TypeInfoManager<EnumType>
    {
        public override string ElementName
        {
            get { return "EnumType"; }
        }
        public override void InitSections(ZirconiaElement<EnumType> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<EnumType> elem)
        {
            base.InitSubElements(elem);

        }
        protected override void AddSubElementForBaseClass(ZirconiaElement<EnumType> elem)
        {
        }
        protected override void AddSubElementForIsSealed(ZirconiaElement<EnumType> elem)
        {
        }


    }
}


