

/*****************************************************************************
 *                                                                           *
 *  FieldInfoManager.ValueManagers.Generated.cs                              *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for FieldInfoManager.          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class FieldInfoManager : InfoManager<Field>
        , IValueContainer<MemberAccessibility, FieldInfoManager.AccessibilityDummyType>
        , IValueContainer<Type, FieldInfoManager.FieldTypeDummyType>
        , IValueContainer<bool, FieldInfoManager.IsStaticDummyType>
        , IValueContainer<bool, FieldInfoManager.IsInitOnlyDummyType>
        , IValueContainer<bool, FieldInfoManager.IsLiteralDummyType>
    {
        public override string ElementName
        {
            get { return "Field"; }
        }
        public override void InitSections(ZirconiaElement<Field> elem)
        {
            base.InitSections(elem);

        }

        public override void InitSubElements(ZirconiaElement<Field> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new EnumSubElement<MemberAccessibility>("Accessibility", new ValueManager<MemberAccessibility, AccessibilityDummyType>(this)));
            elem.SubElements.Add(new ZirconiaSubElement<Type>("Field Type", new ValueManager<Type, FieldTypeDummyType>(this), new SelectTypeMenuItemSource()));
            elem.SubElements.Add(new BooleanSubElement("Static", new ValueManager<bool, IsStaticDummyType>(this)));
            elem.SubElements.Add(new BooleanSubElement("Init Only", new ValueManager<bool, IsInitOnlyDummyType>(this)));
            elem.SubElements.Add(new BooleanSubElement("Literal", new ValueManager<bool, IsLiteralDummyType>(this)));
        }

        public class AccessibilityDummyType { }
        public class FieldTypeDummyType { }
        public class IsStaticDummyType { }
        public class IsInitOnlyDummyType { }
        public class IsLiteralDummyType { }

        MemberAccessibility IValueContainer<MemberAccessibility, FieldInfoManager.AccessibilityDummyType>.Value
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
        Type IValueContainer<Type, FieldInfoManager.FieldTypeDummyType>.Value
        {
            get
            {
                return ProjectElement.FieldType;
            }
            set
            {
                ProjectElement.FieldType = value;
            }
        }
        bool IValueContainer<bool, FieldInfoManager.IsStaticDummyType>.Value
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
        bool IValueContainer<bool, FieldInfoManager.IsInitOnlyDummyType>.Value
        {
            get
            {
                return ProjectElement.IsInitOnly;
            }
            set
            {
                ProjectElement.IsInitOnly = value;
            }
        }
        bool IValueContainer<bool, FieldInfoManager.IsLiteralDummyType>.Value
        {
            get
            {
                return ProjectElement.IsLiteral;
            }
            set
            {
                ProjectElement.IsLiteral = value;
            }
        }
    }
}


