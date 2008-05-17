

/*****************************************************************************
 *                                                                           *
 *  EventElement.ValueManagers.Generated.cs                                  *
 *  15 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 16 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for EventElement.              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class EventElement : ZirconiaElement<Event>
        , IValueContainer<MemberAccessibility, EventElement.AccessibilityDummyType>
        , IValueContainer<EventAccessor, EventElement.AddAccessorDummyType>
        , IValueContainer<Type, EventElement.EventTypeDummyType>
        , IValueContainer<bool, EventElement.IsStaticDummyType>
        , IValueContainer<bool, EventElement.IsVirtualDummyType>
        , IValueContainer<EventAccessor, EventElement.RemoveAccessorDummyType>
    {
        protected override void InitSections()
        {
            base.InitSections();

        }

        protected override void InitSubElements()
        {
            base.InitSubElements();

            SubElements.Add(new EnumSubElement<MemberAccessibility>("Accessibility", new ValueManager<MemberAccessibility, AccessibilityDummyType>(this)));
            SubElements.Add(new ZirconiaSubElement<EventAccessor>("Add Accessor", new ValueManager<EventAccessor, AddAccessorDummyType>(this), new EventAccessorMenuItemSource()));
            SubElements.Add(new ZirconiaSubElement<Type>("Event Type", new ValueManager<Type, EventTypeDummyType>(this), new TypeMenuItemSource()));
            SubElements.Add(new BooleanSubElement("Static", new ValueManager<bool, IsStaticDummyType>(this)));
            SubElements.Add(new BooleanSubElement("Virtual", new ValueManager<bool, IsVirtualDummyType>(this)));
            SubElements.Add(new ZirconiaSubElement<EventAccessor>("Remove Accessor", new ValueManager<EventAccessor, RemoveAccessorDummyType>(this), new EventAccessorMenuItemSource()));
        }

        public class AccessibilityDummyType { }
        public class AddAccessorDummyType { }
        public class EventTypeDummyType { }
        public class IsStaticDummyType { }
        public class IsVirtualDummyType { }
        public class RemoveAccessorDummyType { }

        MemberAccessibility IValueContainer<MemberAccessibility, EventElement.AccessibilityDummyType>.Value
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
        EventAccessor IValueContainer<EventAccessor, EventElement.AddAccessorDummyType>.Value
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
        Type IValueContainer<Type, EventElement.EventTypeDummyType>.Value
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
        bool IValueContainer<bool, EventElement.IsStaticDummyType>.Value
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
        bool IValueContainer<bool, EventElement.IsVirtualDummyType>.Value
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
        EventAccessor IValueContainer<EventAccessor, EventElement.RemoveAccessorDummyType>.Value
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


