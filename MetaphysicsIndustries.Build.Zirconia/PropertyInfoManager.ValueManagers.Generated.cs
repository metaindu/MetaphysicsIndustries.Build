

/*****************************************************************************
 *                                                                           *
 *  PropertyInfoManager.ValueManagers.Generated.cs                           *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for PropertyInfoManager.       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class PropertyInfoManager : InfoManager<Property>
        , IValueContainer<MemberAccessibility, PropertyInfoManager.AccessibilityDummyType>
        , IValueContainer<PropertyAccessor, PropertyInfoManager.GetAccessorDummyType>
        , IValueContainer<bool, PropertyInfoManager.IsStaticDummyType>
        , IValueContainer<bool, PropertyInfoManager.IsVirtualDummyType>
        , IValueContainer<Type, PropertyInfoManager.PropertyTypeDummyType>
        , IValueContainer<PropertyAccessor, PropertyInfoManager.SetAccessorDummyType>
    {
        public override string ElementName
        {
            get { return "Property"; }
        }
        public override void InitSections(ZirconiaElement<Property> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<Property> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new EnumSubElement<MemberAccessibility>("Accessibility", new ValueManager<MemberAccessibility, AccessibilityDummyType>(this)));
            elem.SubElements.Add(new ZirconiaSubElement<PropertyAccessor>("Get Accessor", new ValueManager<PropertyAccessor, GetAccessorDummyType>(this), new PropertyAccessorMenuItemSource()));
            elem.SubElements.Add(new BooleanSubElement("Static", new ValueManager<bool, IsStaticDummyType>(this)));
            elem.SubElements.Add(new BooleanSubElement("Virtual", new ValueManager<bool, IsVirtualDummyType>(this)));
            elem.SubElements.Add(new ZirconiaSubElement<Type>("Property Type", new ValueManager<Type, PropertyTypeDummyType>(this), new SelectTypeMenuItemSource()));
            elem.SubElements.Add(new ZirconiaSubElement<PropertyAccessor>("Set Accessor", new ValueManager<PropertyAccessor, SetAccessorDummyType>(this), new PropertyAccessorMenuItemSource()));
        }

        public class AccessibilityDummyType { }
        public class GetAccessorDummyType { }
        public class IsStaticDummyType { }
        public class IsVirtualDummyType { }
        public class PropertyTypeDummyType { }
        public class SetAccessorDummyType { }

        MemberAccessibility IValueContainer<MemberAccessibility, PropertyInfoManager.AccessibilityDummyType>.Value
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
        PropertyAccessor IValueContainer<PropertyAccessor, PropertyInfoManager.GetAccessorDummyType>.Value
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
        bool IValueContainer<bool, PropertyInfoManager.IsStaticDummyType>.Value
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
        bool IValueContainer<bool, PropertyInfoManager.IsVirtualDummyType>.Value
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
        Type IValueContainer<Type, PropertyInfoManager.PropertyTypeDummyType>.Value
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
        PropertyAccessor IValueContainer<PropertyAccessor, PropertyInfoManager.SetAccessorDummyType>.Value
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


