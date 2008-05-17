

/*****************************************************************************
 *                                                                           *
 *  PropertyElement.ValueManagers.Generated.cs                               *
 *  15 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 16 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for PropertyElement.           *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class PropertyElement : ZirconiaElement<Property>
        , IValueContainer<MemberAccessibility, PropertyElement.AccessibilityDummyType>
        , IValueContainer<PropertyAccessor, PropertyElement.GetAccessorDummyType>
        , IValueContainer<bool, PropertyElement.IsStaticDummyType>
        , IValueContainer<bool, PropertyElement.IsVirtualDummyType>
        , IValueContainer<Type, PropertyElement.PropertyTypeDummyType>
        , IValueContainer<PropertyAccessor, PropertyElement.SetAccessorDummyType>
    {
        protected override void InitSections()
        {
            base.InitSections();

        }

        protected override void InitSubElements()
        {
            base.InitSubElements();

            SubElements.Add(new EnumSubElement<MemberAccessibility>("Accessibility", new ValueManager<MemberAccessibility, AccessibilityDummyType>(this)));
            SubElements.Add(new ZirconiaSubElement<PropertyAccessor>("Get Accessor", new ValueManager<PropertyAccessor, GetAccessorDummyType>(this), new PropertyAccessorMenuItemSource()));
            SubElements.Add(new BooleanSubElement("Static", new ValueManager<bool, IsStaticDummyType>(this)));
            SubElements.Add(new BooleanSubElement("Virtual", new ValueManager<bool, IsVirtualDummyType>(this)));
            SubElements.Add(new ZirconiaSubElement<Type>("Property Type", new ValueManager<Type, PropertyTypeDummyType>(this), new TypeMenuItemSource()));
            SubElements.Add(new ZirconiaSubElement<PropertyAccessor>("Set Accessor", new ValueManager<PropertyAccessor, SetAccessorDummyType>(this), new PropertyAccessorMenuItemSource()));
        }

        public class AccessibilityDummyType { }
        public class GetAccessorDummyType { }
        public class IsStaticDummyType { }
        public class IsVirtualDummyType { }
        public class PropertyTypeDummyType { }
        public class SetAccessorDummyType { }

        MemberAccessibility IValueContainer<MemberAccessibility, PropertyElement.AccessibilityDummyType>.Value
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
        PropertyAccessor IValueContainer<PropertyAccessor, PropertyElement.GetAccessorDummyType>.Value
        {
            get
            {
                return ProjectElement.GetAccessor;
            }
            set
            {
                ProjectElement.GetAccessor = value;
            }
        }
        bool IValueContainer<bool, PropertyElement.IsStaticDummyType>.Value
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
        bool IValueContainer<bool, PropertyElement.IsVirtualDummyType>.Value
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
        Type IValueContainer<Type, PropertyElement.PropertyTypeDummyType>.Value
        {
            get
            {
                return ProjectElement.PropertyType;
            }
            set
            {
                ProjectElement.PropertyType = value;
            }
        }
        PropertyAccessor IValueContainer<PropertyAccessor, PropertyElement.SetAccessorDummyType>.Value
        {
            get
            {
                return ProjectElement.SetAccessor;
            }
            set
            {
                ProjectElement.SetAccessor = value;
            }
        }
    }
}


