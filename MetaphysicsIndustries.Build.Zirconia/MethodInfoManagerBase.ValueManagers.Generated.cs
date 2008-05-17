

/*****************************************************************************
 *                                                                           *
 *  MethodInfoManagerBase.ValueManagers.Generated.cs                         *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for MethodInfoManagerBase<T>.  *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class MethodInfoManagerBase<T> : InfoManager<T>
        , IValueContainer<MemberAccessibility, MethodInfoManagerBase<T>.AccessibilityDummyType>
        , IValueContainer<bool, MethodInfoManagerBase<T>.IsAbstractDummyType>
        , IValueContainer<bool, MethodInfoManagerBase<T>.IsOverriddenDummyType>
        , IValueContainer<bool, MethodInfoManagerBase<T>.IsSealedDummyType>
        , IValueContainer<bool, MethodInfoManagerBase<T>.IsStaticDummyType>
        , IValueContainer<bool, MethodInfoManagerBase<T>.IsVirtualDummyType>
        , IValueContainer<Type, MethodInfoManagerBase<T>.ReturnTypeDummyType>
        , ICollectionContainer<Parameter, MethodInfoManagerBase<T>.ParametersDummyType>
        , ICollectionContainer<LocalVar, MethodInfoManagerBase<T>.LocalVarsDummyType>
        , ICollectionContainer<Statement, MethodInfoManagerBase<T>.StatementsDummyType>
        where T : Method
    {
        public override string ElementName
        {
            get { return "MethodBase<T>"; }
        }
        public override void InitSections(ZirconiaElement<T> elem)
        {
            base.InitSections(elem);

            AddSectionForParameters(elem);
            elem.Sections.Add(new LocalVarElementSection(new CollectionValueManager<LocalVar, LocalVarsDummyType>(this)));
            elem.Sections.Add(new StatementElementSection(new CollectionValueManager<Statement, StatementsDummyType>(this)));
        }

        public override void InitSubElements(ZirconiaElement<T> elem)
        {
            base.InitSubElements(elem);

            AddSubElementForAccessibility(elem);
            AddSubElementForIsAbstract(elem);
            AddSubElementForIsOverridden(elem);
            AddSubElementForIsSealed(elem);
            AddSubElementForIsStatic(elem);
            AddSubElementForIsVirtual(elem);
            AddSubElementForReturnType(elem);
        }
        protected virtual void AddSubElementForAccessibility(ZirconiaElement<T> elem)
        {
            elem.SubElements.Add(new EnumSubElement<MemberAccessibility>("Accessibility", new ValueManager<MemberAccessibility, AccessibilityDummyType>(this)));
        }
        protected virtual void AddSubElementForIsAbstract(ZirconiaElement<T> elem)
        {
            elem.SubElements.Add(new BooleanSubElement("Abstract", new ValueManager<bool, IsAbstractDummyType>(this)));
        }
        protected virtual void AddSubElementForIsOverridden(ZirconiaElement<T> elem)
        {
            elem.SubElements.Add(new BooleanSubElement("Overridden", new ValueManager<bool, IsOverriddenDummyType>(this)));
        }
        protected virtual void AddSubElementForIsSealed(ZirconiaElement<T> elem)
        {
            elem.SubElements.Add(new BooleanSubElement("Sealed", new ValueManager<bool, IsSealedDummyType>(this)));
        }
        protected virtual void AddSubElementForIsStatic(ZirconiaElement<T> elem)
        {
            elem.SubElements.Add(new BooleanSubElement("Static", new ValueManager<bool, IsStaticDummyType>(this)));
        }
        protected virtual void AddSubElementForIsVirtual(ZirconiaElement<T> elem)
        {
            elem.SubElements.Add(new BooleanSubElement("Virtual", new ValueManager<bool, IsVirtualDummyType>(this)));
        }
        protected virtual void AddSubElementForReturnType(ZirconiaElement<T> elem)
        {
            elem.SubElements.Add(new ZirconiaSubElement<Type>("Return Type", new ValueManager<Type, ReturnTypeDummyType>(this), new SelectReturnTypeMenuItemSource()));
        }
        protected virtual void AddSectionForParameters(ZirconiaElement<T> elem)
        {
            elem.Sections.Add(new ParameterElementSection(new CollectionValueManager<Parameter, ParametersDummyType>(this)));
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

        MemberAccessibility IValueContainer<MemberAccessibility, MethodInfoManagerBase<T>.AccessibilityDummyType>.Value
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
        bool IValueContainer<bool, MethodInfoManagerBase<T>.IsAbstractDummyType>.Value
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
        bool IValueContainer<bool, MethodInfoManagerBase<T>.IsOverriddenDummyType>.Value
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
        bool IValueContainer<bool, MethodInfoManagerBase<T>.IsSealedDummyType>.Value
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
        bool IValueContainer<bool, MethodInfoManagerBase<T>.IsStaticDummyType>.Value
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
        bool IValueContainer<bool, MethodInfoManagerBase<T>.IsVirtualDummyType>.Value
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
        Type IValueContainer<Type, MethodInfoManagerBase<T>.ReturnTypeDummyType>.Value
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
        ICollection<Parameter> ICollectionContainer<Parameter, MethodInfoManagerBase<T>.ParametersDummyType>.Collection
        {
            get
            {
                return ProjectElement.Parameters;
            }
        }
        ICollection<LocalVar> ICollectionContainer<LocalVar, MethodInfoManagerBase<T>.LocalVarsDummyType>.Collection
        {
            get
            {
                return ProjectElement.LocalVars;
            }
        }
        ICollection<Statement> ICollectionContainer<Statement, MethodInfoManagerBase<T>.StatementsDummyType>.Collection
        {
            get
            {
                return ProjectElement.Statements;
            }
        }
    }
}


