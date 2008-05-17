

/*****************************************************************************
 *                                                                           *
 *  StaticConstructorInfoManager.ValueManagers.Generated.cs                  *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   StaticConstructorInfoManager.                                           *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class StaticConstructorInfoManager : ConstructorInfoManagerBase<StaticConstructor>
    {
        public override string ElementName
        {
            get { return "StaticConstructor"; }
        }
        public override void InitSections(ZirconiaElement<StaticConstructor> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<StaticConstructor> elem)
        {
            base.InitSubElements(elem);

        }
        protected override void AddSubElementForIsVirtual(ZirconiaElement<StaticConstructor> elem)
        {
        }
        protected override void AddSubElementForAccessibility(ZirconiaElement<StaticConstructor> elem)
        {
        }
        protected override void AddSectionForParameters(ZirconiaElement<StaticConstructor> elem)
        {
        }


    }
}


