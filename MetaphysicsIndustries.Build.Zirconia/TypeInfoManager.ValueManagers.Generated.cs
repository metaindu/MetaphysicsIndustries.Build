

/*****************************************************************************
 *                                                                           *
 *  TypeInfoManager.ValueManagers.Generated.cs                               *
 *  16 February 2008                                                         *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 25 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for TypeInfoManager<T>.        *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class TypeInfoManager<T> : InfoManager<T>
        , IValueContainer<string, TypeInfoManager<T>.DescriptionDummyType>
        , IValueContainer<TypeVisibility, TypeInfoManager<T>.VisibilityDummyType>
        , IValueContainer<bool, TypeInfoManager<T>.IsSealedDummyType>
        , IValueContainer<bool, TypeInfoManager<T>.IsAbstractDummyType>
        , IValueContainer<bool, TypeInfoManager<T>.IsStaticDummyType>
        , IValueContainer<Class, TypeInfoManager<T>.BaseClassDummyType>
        , IValueContainer<StaticConstructor, TypeInfoManager<T>.StaticConstructorDummyType>
        , ICollectionContainer<Constructor, TypeInfoManager<T>.ConstructorsDummyType>
        , ICollectionContainer<Method, TypeInfoManager<T>.MethodsDummyType>
        , ICollectionContainer<Property, TypeInfoManager<T>.PropertiesDummyType>
        , ICollectionContainer<Event, TypeInfoManager<T>.EventsDummyType>
        , ICollectionContainer<Field, TypeInfoManager<T>.FieldsDummyType>
        where T : Type
    {
        public override string ElementName
        {
            get { return "Type<T>"; }
        }
        public override void InitSections(ZirconiaElement<T> elem)
        {
            base.InitSections(elem);

            AddSectionForConstructors(elem);
            elem.Sections.Add(new MethodElementSection(new CollectionValueManager<Method, MethodsDummyType>(this)));
            elem.Sections.Add(new PropertyElementSection(new CollectionValueManager<Property, PropertiesDummyType>(this)));
            elem.Sections.Add(new EventElementSection(new CollectionValueManager<Event, EventsDummyType>(this)));
            AddSectionForFields(elem);
        }

        public override void InitSubElements(ZirconiaElement<T> elem)
        {
            base.InitSubElements(elem);

            elem.SubElements.Add(new StringSubElement("Description", new ValueManager<string, DescriptionDummyType>(this)));
            elem.SubElements.Add(new EnumSubElement<TypeVisibility>("Visibility", new ValueManager<TypeVisibility, VisibilityDummyType>(this)));
            AddSubElementForIsSealed(elem);
            AddSubElementForIsAbstract(elem);
            AddSubElementForIsStatic(elem);
            AddSubElementForBaseClass(elem);
            AddSubElementForStaticConstructor(elem);
        }
        protected virtual void AddSubElementForIsSealed(ZirconiaElement<T> elem)
        {
            elem.SubElements.Add(new BooleanSubElement("Sealed", new ValueManager<bool, IsSealedDummyType>(this)));
        }
        protected virtual void AddSubElementForIsAbstract(ZirconiaElement<T> elem)
        {
            elem.SubElements.Add(new BooleanSubElement("Abstract", new ValueManager<bool, IsAbstractDummyType>(this)));
        }
        protected virtual void AddSubElementForIsStatic(ZirconiaElement<T> elem)
        {
            elem.SubElements.Add(new BooleanSubElement("Static", new ValueManager<bool, IsStaticDummyType>(this)));
        }
        protected virtual void AddSubElementForBaseClass(ZirconiaElement<T> elem)
        {
            elem.SubElements.Add(new ZirconiaSubElement<Class>("Base Class", new ValueManager<Class, BaseClassDummyType>(this), new ClassMenuItemSource()));
        }
        protected virtual void AddSubElementForStaticConstructor(ZirconiaElement<T> elem)
        {
            elem.SubElements.Add(new ZirconiaSubElement<StaticConstructor>("Static Constructor", new ValueManager<StaticConstructor, StaticConstructorDummyType>(this), new StaticConstructorMenuItemSource()));
        }
        protected virtual void AddSectionForConstructors(ZirconiaElement<T> elem)
        {
            elem.Sections.Add(new ConstructorElementSection(new CollectionValueManager<Constructor, ConstructorsDummyType>(this)));
        }
        protected virtual void AddSectionForFields(ZirconiaElement<T> elem)
        {
            elem.Sections.Add(new FieldElementSection(new CollectionValueManager<Field, FieldsDummyType>(this)));
        }

        public class DescriptionDummyType { }
        public class VisibilityDummyType { }
        public class IsSealedDummyType { }
        public class IsAbstractDummyType { }
        public class IsStaticDummyType { }
        public class BaseClassDummyType { }
        public class StaticConstructorDummyType { }
        public class ConstructorsDummyType { }
        public class MethodsDummyType { }
        public class PropertiesDummyType { }
        public class EventsDummyType { }
        public class FieldsDummyType { }

        string IValueContainer<string, TypeInfoManager<T>.DescriptionDummyType>.Value
        {
            get
            {
                return ProjectElement.Description;
            }
            set
            {
                ProjectElement.Description = value;
            }
        }
        TypeVisibility IValueContainer<TypeVisibility, TypeInfoManager<T>.VisibilityDummyType>.Value
        {
            get
            {
                return ProjectElement.Visibility;
            }
            set
            {
                ProjectElement.Visibility = value;
            }
        }
        bool IValueContainer<bool, TypeInfoManager<T>.IsSealedDummyType>.Value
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
        bool IValueContainer<bool, TypeInfoManager<T>.IsAbstractDummyType>.Value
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
        bool IValueContainer<bool, TypeInfoManager<T>.IsStaticDummyType>.Value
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
        Class IValueContainer<Class, TypeInfoManager<T>.BaseClassDummyType>.Value
        {
            get
            {
                return ProjectElement.BaseClass;
            }
            set
            {
                ProjectElement.BaseClass = value;
            }
        }
        StaticConstructor IValueContainer<StaticConstructor, TypeInfoManager<T>.StaticConstructorDummyType>.Value
        {
            get
            {
                return ProjectElement.StaticConstructor;
            }
            set
            {
                ProjectElement.StaticConstructor = value;
            }
        }
        ICollection<Constructor> ICollectionContainer<Constructor, TypeInfoManager<T>.ConstructorsDummyType>.Collection
        {
            get
            {
                return ProjectElement.Constructors;
            }
        }
        ICollection<Method> ICollectionContainer<Method, TypeInfoManager<T>.MethodsDummyType>.Collection
        {
            get
            {
                return ProjectElement.Methods;
            }
        }
        ICollection<Property> ICollectionContainer<Property, TypeInfoManager<T>.PropertiesDummyType>.Collection
        {
            get
            {
                return ProjectElement.Properties;
            }
        }
        ICollection<Event> ICollectionContainer<Event, TypeInfoManager<T>.EventsDummyType>.Collection
        {
            get
            {
                return ProjectElement.Events;
            }
        }
        ICollection<Field> ICollectionContainer<Field, TypeInfoManager<T>.FieldsDummyType>.Collection
        {
            get
            {
                return ProjectElement.Fields;
            }
        }
    }
}


