

/*****************************************************************************
 *                                                                           *
 *  EventInfoManager.ValueManagers.Generated.cs                              *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for EventInfoManager.          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class EventInfoManager : InfoManager<Event>
        , IValueContainer<MemberAccessibility, EventInfoManager.AccessibilityDummyType>
        , IValueContainer<EventAccessor, EventInfoManager.AddAccessorDummyType>
        , IValueContainer<Type, EventInfoManager.EventTypeDummyType>
        , IValueContainer<bool, EventInfoManager.IsStaticDummyType>
        , IValueContainer<bool, EventInfoManager.IsVirtualDummyType>
        , IValueContainer<EventAccessor, EventInfoManager.RemoveAccessorDummyType>
    {
        public override string ElementName
        {
            get { return "Event"; }
        }
        public override void InitSections(ZirconiaElement<Event> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<Event> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new EnumSubElement<MemberAccessibility>("Accessibility", new ValueManager<MemberAccessibility, AccessibilityDummyType>(this)));
            elem.SubElements.Add(new ZirconiaSubElement<EventAccessor>("Add Accessor", new ValueManager<EventAccessor, AddAccessorDummyType>(this), new EventAccessorMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<Type>("Event Type", new ValueManager<Type, EventTypeDummyType>(this), new SelectTypeMenuItemSource()));
            elem.SubElements.Add(new BooleanSubElement("Static", new ValueManager<bool, IsStaticDummyType>(this)));
            elem.SubElements.Add(new BooleanSubElement("Virtual", new ValueManager<bool, IsVirtualDummyType>(this)));
            elem.SubElements.Add(new ZirconiaSubElement<EventAccessor>("Remove Accessor", new ValueManager<EventAccessor, RemoveAccessorDummyType>(this), new EventAccessorMenuItemSource()));
        }

        public class AccessibilityDummyType { }
        public class AddAccessorDummyType { }
        public class EventTypeDummyType { }
        public class IsStaticDummyType { }
        public class IsVirtualDummyType { }
        public class RemoveAccessorDummyType { }

        MemberAccessibility IValueContainer<MemberAccessibility, EventInfoManager.AccessibilityDummyType>.Value
        {
            get
            {
                return ProjectElement.Accessibility;
            }
            set
            {
                ProjectElement.Accessibility = value;
            }
        }
        EventAccessor IValueContainer<EventAccessor, EventInfoManager.AddAccessorDummyType>.Value
        {
            get
            {
                return ProjectElement.AddAccessor;
            }
            set
            {
                ProjectElement.AddAccessor = value;
            }
        }
        Type IValueContainer<Type, EventInfoManager.EventTypeDummyType>.Value
        {
            get
            {
                return ProjectElement.EventType;
            }
            set
            {
                ProjectElement.EventType = value;
            }
        }
        bool IValueContainer<bool, EventInfoManager.IsStaticDummyType>.Value
        {
            get
            {
                return ProjectElement.IsStatic;
            }
            set
            {
                ProjectElement.IsStatic = value;
            }
        }
        bool IValueContainer<bool, EventInfoManager.IsVirtualDummyType>.Value
        {
            get
            {
                return ProjectElement.IsVirtual;
            }
            set
            {
                ProjectElement.IsVirtual = value;
            }
        }
        EventAccessor IValueContainer<EventAccessor, EventInfoManager.RemoveAccessorDummyType>.Value
        {
            get
            {
                return ProjectElement.RemoveAccessor;
            }
            set
            {
                ProjectElement.RemoveAccessor = value;
            }
        }
    }
}


