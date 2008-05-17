

/*****************************************************************************
 *                                                                           *
 *  ConstructorInfoManagerBase.ValueManagers.Generated.cs                    *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for                            *
 *   ConstructorInfoManagerBase<T>.                                          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class ConstructorInfoManagerBase<T> : MethodInfoManagerBase<T>
        where T : Constructor
    {
        public override string ElementName
        {
            get { return "ConstructorBase<T>"; }
        }
        public override void InitSections(ZirconiaElement<T> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<T> elem)
        {
            base.InitSubElements(elem);

        }
        protected override void AddSubElementForReturnType(ZirconiaElement<T> elem)
        {
        }
        protected override void AddSubElementForIsAbstract(ZirconiaElement<T> elem)
        {
        }
        protected override void AddSubElementForIsOverridden(ZirconiaElement<T> elem)
        {
        }
        protected override void AddSubElementForIsSealed(ZirconiaElement<T> elem)
        {
        }
        protected override void AddSubElementForIsStatic(ZirconiaElement<T> elem)
        {
        }
        protected override void AddSubElementForIsVirtual(ZirconiaElement<T> elem)
        {
        }


    }
}


