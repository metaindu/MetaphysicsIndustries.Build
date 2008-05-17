

/*****************************************************************************
 *                                                                           *
 *  TypeElement.ValueManagers.Generated.cs                                   *
 *  15 January 2008                                                          *
 *  Project: MetaphysicsIndustries.Build.Zirconia                            *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *  Date Generated: 16 February 2008                                         *
 *                                                                           *
 *   Sections, SubElements, and ValueManagers for TypeElement<T>.            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class TypeElement<T> : ZirconiaElement<T>
        , IValueContainer<string, TypeElement<T>.DescriptionDummyType>
        , IValueContainer<TypeVisibility, TypeElement<T>.VisibilityDummyType>
        , IValueContainer<bool, TypeElement<T>.IsSealedDummyType>
        , IValueContainer<bool, TypeElement<T>.IsAbstractDummyType>
        , IValueContainer<bool, TypeElement<T>.IsStaticDummyType>
        , IValueContainer<Class, TypeElement<T>.BaseClassDummyType>
        , IValueContainer<StaticConstructor, TypeElement<T>.StaticConstructorDummyType>
        , ICollectionContainer<Constructor, TypeElement<T>.ConstructorsDummyType>
        , ICollectionContainer<Method, TypeElement<T>.MethodsDummyType>
        , ICollectionContainer<Property, TypeElement<T>.PropertiesDummyType>
        , ICollectionContainer<Event, TypeElement<T>.EventsDummyType>
        , ICollectionContainer<Field, TypeElement<T>.FieldsDummyType>
        where T : Type
    {
        protected override void InitSections()
        {
            base.InitSections();

            AddSectionForConstructors();
            Sections.Add(new MethodElementSection(new CollectionValueManager<Method, MethodsDummyType>(this)));
            Sections.Add(new PropertyElementSection(new CollectionValueManager<Property, PropertiesDummyType>(this)));
            Sections.Add(new EventElementSection(new CollectionValueManager<Event, EventsDummyType>(this)));
            AddSectionForFields();
        }

        protected override void InitSubElements()
        {
            base.InitSubElements();

            SubElements.Add(new StringSubElement("Description", new ValueManager<string, DescriptionDummyType>(this)));
            SubElements.Add(new EnumSubElement<TypeVisibility>("Visibility", new ValueManager<TypeVisibility, VisibilityDummyType>(this)));
            AddSubElementForIsSealed();
            SubElements.Add(new BooleanSubElement("Abstract", new ValueManager<bool, IsAbstractDummyType>(this)));
            SubElements.Add(new BooleanSubElement("Static", new ValueManager<bool, IsStaticDummyType>(this)));
            AddSubElementForBaseClass();
            AddSubElementForStaticConstructor();
        }
        protected virtual void AddSubElementForIsSealed()
        {
            SubElements.Add(new BooleanSubElement("Sealed", new ValueManager<bool, IsSealedDummyType>(this)));
        }
        protected virtual void AddSubElementForBaseClass()
        {
            SubElements.Add(new ZirconiaSubElement<Class>("Base Class", new ValueManager<Class, BaseClassDummyType>(this), new ClassMenuItemSource()));
        }
        protected virtual void AddSubElementForStaticConstructor()
        {
            SubElements.Add(new ZirconiaSubElement<StaticConstructor>("Static Constructor", new ValueManager<StaticConstructor, StaticConstructorDummyType>(this), new StaticConstructorMenuItemSource()));
        }
        protected virtual void AddSectionForConstructors()
        {
            Sections.Add(new ConstructorElementSection(new CollectionValueManager<Constructor, ConstructorsDummyType>(this)));
        }
        protected virtual void AddSectionForFields()
        {
            Sections.Add(new FieldElementSection(new CollectionValueManager<Field, FieldsDummyType>(this)));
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

        string IValueContainer<string, TypeElement<T>.DescriptionDummyType>.Value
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
        TypeVisibility IValueContainer<TypeVisibility, TypeElement<T>.VisibilityDummyType>.Value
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
        bool IValueContainer<bool, TypeElement<T>.IsSealedDummyType>.Value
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
        bool IValueContainer<bool, TypeElement<T>.IsAbstractDummyType>.Value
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
        bool IValueContainer<bool, TypeElement<T>.IsStaticDummyType>.Value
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
        Class IValueContainer<Class, TypeElement<T>.BaseClassDummyType>.Value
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
        StaticConstructor IValueContainer<StaticConstructor, TypeElement<T>.StaticConstructorDummyType>.Value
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
        ICollection<Constructor> ICollectionContainer<Constructor, TypeElement<T>.ConstructorsDummyType>.Collection
        {
            get
            {
                return ProjectElement.Constructors;
            }
        }
        ICollection<Method> ICollectionContainer<Method, TypeElement<T>.MethodsDummyType>.Collection
        {
            get
            {
                return ProjectElement.Methods;
            }
        }
        ICollection<Property> ICollectionContainer<Property, TypeElement<T>.PropertiesDummyType>.Collection
        {
            get
            {
                return ProjectElement.Properties;
            }
        }
        ICollection<Event> ICollectionContainer<Event, TypeElement<T>.EventsDummyType>.Collection
        {
            get
            {
                return ProjectElement.Events;
            }
        }
        ICollection<Field> ICollectionContainer<Field, TypeElement<T>.FieldsDummyType>.Collection
        {
            get
            {
                return ProjectElement.Fields;
            }
        }
    }
}


