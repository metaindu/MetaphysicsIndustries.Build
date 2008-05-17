

/*****************************************************************************
 *                                                                           *
 *  NamespaceInfoManager.ValueManagers.Generated.cs                          *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for NamespaceInfoManager.      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class NamespaceInfoManager : InfoManager<Namespace>
        , ICollectionContainer<Namespace, NamespaceInfoManager.NamespacesDummyType>
        , ICollectionContainer<Type, NamespaceInfoManager.TypesDummyType>
    {
        public override string ElementName
        {
            get { return "Namespace"; }
        }
        public override void InitSections(ZirconiaElement<Namespace> elem)
        {
            base.InitSections(elem);

            elem.Sections.Add(new NamespaceElementSection(new CollectionValueManager<Namespace, NamespacesDummyType>(this)));
            elem.Sections.Add(new TypeElementSection(new CollectionValueManager<Type, TypesDummyType>(this)));
        }

        public override void InitSubElements(ZirconiaElement<Namespace> elem)
        {
            base.InitSubElements(elem);

        }

        public class NamespacesDummyType { }
        public class TypesDummyType { }

        ICollection<Namespace> ICollectionContainer<Namespace, NamespaceInfoManager.NamespacesDummyType>.Collection
        {
            get
            {
                return ProjectElement.Namespaces;
            }
        }
        ICollection<Type> ICollectionContainer<Type, NamespaceInfoManager.TypesDummyType>.Collection
        {
            get
            {
                return ProjectElement.Types;
            }
        }
    }
}


