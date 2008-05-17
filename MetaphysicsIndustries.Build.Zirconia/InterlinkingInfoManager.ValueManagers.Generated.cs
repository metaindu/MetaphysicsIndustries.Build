

/*****************************************************************************
 *                                                                           *
 *  InterlinkingInfoManager.ValueManagers.Generated.cs                       *
 *  25 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for InterlinkingInfoManager.   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class InterlinkingInfoManager : InfoManager<Interlinking>
        , IValueContainer<Class, InterlinkingInfoManager.ParentClassDummyType>
        , IValueContainer<Class, InterlinkingInfoManager.ChildClassDummyType>
        , IValueContainer<bool, InterlinkingInfoManager.OrderedDummyType>
    {
        public override string ElementName
        {
            get { return "Interlinking"; }
        }
        public override void InitSections(ZirconiaElement<Interlinking> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<Interlinking> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new ZirconiaSubElement<Class>("Parent Class", new ValueManager<Class, ParentClassDummyType>(this), new ClassMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<Class>("Child Class", new ValueManager<Class, ChildClassDummyType>(this), new ClassMenuItemSource()));
            elem.SubElements.Add(new BooleanSubElement("Ordered", new ValueManager<bool, OrderedDummyType>(this)));
        }

        public class ParentClassDummyType { }
        public class ChildClassDummyType { }
        public class OrderedDummyType { }

        Class IValueContainer<Class, InterlinkingInfoManager.ParentClassDummyType>.Value
        {
            get
            {
                return ProjectElement.ParentClass;
            }
            set
            {
                ProjectElement.ParentClass = value;
            }
        }
        Class IValueContainer<Class, InterlinkingInfoManager.ChildClassDummyType>.Value
        {
            get
            {
                return ProjectElement.ChildClass;
            }
            set
            {
                ProjectElement.ChildClass = value;
            }
        }
        bool IValueContainer<bool, InterlinkingInfoManager.OrderedDummyType>.Value
        {
            get
            {
                return ProjectElement.Ordered;
            }
            set
            {
                ProjectElement.Ordered = value;
            }
        }
    }
}


