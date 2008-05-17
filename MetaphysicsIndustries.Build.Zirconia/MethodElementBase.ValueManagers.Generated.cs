

/*****************************************************************************
 *                                                                           *
 *  MethodElementBase.ValueManagers.Generated.cs                             *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 16 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for MethodElementBase<T>.      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class MethodElementBase<T> : ZirconiaElement<T>
        , IValueContainer<MemberAccessibility, MethodElementBase<T>.AccessibilityDummyType>
        , IValueContainer<bool, MethodElementBase<T>.IsAbstractDummyType>
        , IValueContainer<bool, MethodElementBase<T>.IsOverriddenDummyType>
        , IValueContainer<bool, MethodElementBase<T>.IsSealedDummyType>
        , IValueContainer<bool, MethodElementBase<T>.IsStaticDummyType>
        , IValueContainer<bool, MethodElementBase<T>.IsVirtualDummyType>
        , IValueContainer<Type, MethodElementBase<T>.ReturnTypeDummyType>
        , ICollectionContainer<Parameter, MethodElementBase<T>.ParametersDummyType>
        , ICollectionContainer<LocalVar, MethodElementBase<T>.LocalVarsDummyType>
        , ICollectionContainer<Statement, MethodElementBase<T>.StatementsDummyType>
        where T : Method
    {
        protected override void InitSections()
        {
            base.InitSections();

            Sections.Add(new ParameterElementSection(new CollectionValueManager<Parameter, ParametersDummyType>(this)));
            Sections.Add(new LocalVarElementSection(new CollectionValueManager<LocalVar, LocalVarsDummyType>(this)));
            Sections.Add(new StatementElementSection(new CollectionValueManager<Statement, StatementsDummyType>(this)));
        }

        protected override void InitSubElements()
        {
            base.InitSubElements();

            SubElements.Add(new EnumSubElement<MemberAccessibility>("Accessibility", new ValueManager<MemberAccessibility, AccessibilityDummyType>(this)));
            SubElements.Add(new BooleanSubElement("Abstract", new ValueManager<bool, IsAbstractDummyType>(this)));
            SubElements.Add(new BooleanSubElement("Overridden", new ValueManager<bool, IsOverriddenDummyType>(this)));
            SubElements.Add(new BooleanSubElement("Sealed", new ValueManager<bool, IsSealedDummyType>(this)));
            AddSubElementForIsStatic();
            SubElements.Add(new BooleanSubElement("Virtual", new ValueManager<bool, IsVirtualDummyType>(this)));
            AddSubElementForReturnType();
        }
        protected virtual void AddSubElementForIsStatic()
        {
            SubElements.Add(new BooleanSubElement("Static", new ValueManager<bool, IsStaticDummyType>(this)));
        }
        protected virtual void AddSubElementForReturnType()
        {
            SubElements.Add(new ZirconiaSubElement<Type>("Return Type", new ValueManager<Type, ReturnTypeDummyType>(this), new TypeMenuItemSource()));
        }

        public class AccessibilityDummyType { }
        public class IsAbstractDummyType { }
        public class IsOverriddenDummyType { }
        public class IsSealedDummyType { }
        public class IsStaticDummyType { }
        public class IsVirtualDummyType { }
        public class ReturnTypeDummyType { }
        public class ParametersDummyType { }
        public class LocalVarsDummyType { }
        public class StatementsDummyType { }

        MemberAccessibility IValueContainer<MemberAccessibility, MethodElementBase<T>.AccessibilityDummyType>.Value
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
        bool IValueContainer<bool, MethodElementBase<T>.IsAbstractDummyType>.Value
        {
            get
            {
                return ProjectElement.IsAbstract;
            }
            set
            {
                ProjectElement.IsAbstract = value;
            }
        }
        bool IValueContainer<bool, MethodElementBase<T>.IsOverriddenDummyType>.Value
        {
            get
            {
                return ProjectElement.IsOverridden;
            }
            set
            {
                ProjectElement.IsOverridden = value;
            }
        }
        bool IValueContainer<bool, MethodElementBase<T>.IsSealedDummyType>.Value
        {
            get
            {
                return ProjectElement.IsSealed;
            }
            set
            {
                ProjectElement.IsSealed = value;
            }
        }
        bool IValueContainer<bool, MethodElementBase<T>.IsStaticDummyType>.Value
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
        bool IValueContainer<bool, MethodElementBase<T>.IsVirtualDummyType>.Value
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
        Type IValueContainer<Type, MethodElementBase<T>.ReturnTypeDummyType>.Value
        {
            get
            {
                return ProjectElement.ReturnType;
            }
            set
            {
                ProjectElement.ReturnType = value;
            }
        }
        ICollection<Parameter> ICollectionContainer<Parameter, MethodElementBase<T>.ParametersDummyType>.Collection
        {
            get
            {
                return ProjectElement.Parameters;
            }
        }
        ICollection<LocalVar> ICollectionContainer<LocalVar, MethodElementBase<T>.LocalVarsDummyType>.Collection
        {
            get
            {
                return ProjectElement.LocalVars;
            }
        }
        ICollection<Statement> ICollectionContainer<Statement, MethodElementBase<T>.StatementsDummyType>.Collection
        {
            get
            {
                return ProjectElement.Statements;
            }
        }
    }
}


