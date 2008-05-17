

/*****************************************************************************
 *                                                                           *
 *  NamespaceElement.ValueManagers.Generated.cs                              *
 *  20 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 16 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for NamespaceElement.          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class NamespaceElement : ZirconiaElement<Namespace>
        , ICollectionContainer<Namespace, NamespaceElement.NamespacesDummyType>
        , ICollectionContainer<Type, NamespaceElement.TypesDummyType>
    {
        protected override void InitSections()
        {
            base.InitSections();

            Sections.Add(new NamespaceElementSection(new CollectionValueManager<Namespace, NamespacesDummyType>(this)));
            Sections.Add(new TypeElementSection(new CollectionValueManager<Type, TypesDummyType>(this)));
        }

        protected override void InitSubElements()
        {
            base.InitSubElements();

        }

        public class NamespacesDummyType { }
        public class TypesDummyType { }

        ICollection<Namespace> ICollectionContainer<Namespace, NamespaceElement.NamespacesDummyType>.Collection
        {
            get
            {
                return ProjectElement.Namespaces;
            }
        }
        ICollection<Type> ICollectionContainer<Type, NamespaceElement.TypesDummyType>.Collection
        {
            get
            {
                return ProjectElement.Types;
            }
        }
    }
}


