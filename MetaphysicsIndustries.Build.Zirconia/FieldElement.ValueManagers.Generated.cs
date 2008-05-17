

/*****************************************************************************
 *                                                                           *
 *  FieldElement.ValueManagers.Generated.cs                                  *
 *  15 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 16 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for FieldElement.              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class FieldElement : ZirconiaElement<Field>
        , IValueContainer<MemberAccessibility, FieldElement.AccessibilityDummyType>
        , IValueContainer<Type, FieldElement.FieldTypeDummyType>
        , IValueContainer<bool, FieldElement.IsStaticDummyType>
        , IValueContainer<bool, FieldElement.IsInitOnlyDummyType>
        , IValueContainer<bool, FieldElement.IsLiteralDummyType>
    {
        protected override void InitSections()
        {
            base.InitSections();

        }

        protected override void InitSubElements()
        {
            base.InitSubElements();

            SubElements.Add(new EnumSubElement<MemberAccessibility>("Accessibility", new ValueManager<MemberAccessibility, AccessibilityDummyType>(this)));
            SubElements.Add(new ZirconiaSubElement<Type>("Field Type", new ValueManager<Type, FieldTypeDummyType>(this), new TypeMenuItemSource()));
            SubElements.Add(new BooleanSubElement("Static", new ValueManager<bool, IsStaticDummyType>(this)));
            SubElements.Add(new BooleanSubElement("Init Only", new ValueManager<bool, IsInitOnlyDummyType>(this)));
            SubElements.Add(new BooleanSubElement("Literal", new ValueManager<bool, IsLiteralDummyType>(this)));
        }

        public class AccessibilityDummyType { }
        public class FieldTypeDummyType { }
        public class IsStaticDummyType { }
        public class IsInitOnlyDummyType { }
        public class IsLiteralDummyType { }

        MemberAccessibility IValueContainer<MemberAccessibility, FieldElement.AccessibilityDummyType>.Value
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
        Type IValueContainer<Type, FieldElement.FieldTypeDummyType>.Value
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
        bool IValueContainer<bool, FieldElement.IsStaticDummyType>.Value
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
        bool IValueContainer<bool, FieldElement.IsInitOnlyDummyType>.Value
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
        bool IValueContainer<bool, FieldElement.IsLiteralDummyType>.Value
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


