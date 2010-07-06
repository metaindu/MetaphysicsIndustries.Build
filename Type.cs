
/*****************************************************************************
 *                                                                           *
 *  Type.cs                                                                  *
 *  27 January 2007                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A simple shell class that inherits from IType. Used mainly to allow      *
 *    UITypeEditor to function correctly. It is implemented as a shell       *
 *    instead of a replacement for IType to allow Interface to possibly      *
 *    inherit from some other class in the future.                           *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;
using System.ComponentModel;
using System.Diagnostics;

namespace MetaphysicsIndustries.Build
{
    [Browsable(true)]
    [Editor("MetaphysicsIndustries.Build.TypeSelectionEditor", typeof(System.Drawing.Design.UITypeEditor))]
    [TypeConverterAttribute("MetaphysicsIndustries.Build.TypeConverter")]
    public abstract class Type : ProjectElement, IComparable<Type>, IDisposable//, ISerializable
    {
        private static Dictionary<KeyValuePair<Type, Type>, Type> _singleArgumentConstructedTypes = new Dictionary<KeyValuePair<Type, Type>, Type>();
        private static Dictionary<KeyValuePair<Type, KeyValuePair<Type, Type>>, Type> _doubleArgumentConstructedTypes = new Dictionary<KeyValuePair<Type, KeyValuePair<Type, Type>>, Type>();

        public static Type MakeConstructedType(Type genericTypeDefinition, params Type[] genericTypeArguments)
        {
            return MakeConstructedType(genericTypeDefinition, Array.AsReadOnly(genericTypeArguments));
        }

        public static Type MakeConstructedType(Type genericTypeDefinition, IList<Type> genericTypeArguments)
        {
            int count = genericTypeArguments.Count;

            if (count == 1)
            {
                KeyValuePair<Type, Type> kvp = new KeyValuePair<Type, Type>(genericTypeDefinition, genericTypeArguments[0]);
                if (_singleArgumentConstructedTypes.ContainsKey(kvp))
                {
                    return _singleArgumentConstructedTypes[kvp];
                }

                Type ret = MakeConstructedType2(genericTypeDefinition, genericTypeArguments);
                _singleArgumentConstructedTypes[kvp] = ret;
                return ret;
            }
            else if (count == 2)
            {
                KeyValuePair<Type, KeyValuePair<Type, Type>> kvp = new KeyValuePair<Type, KeyValuePair<Type, Type>>(genericTypeDefinition, new KeyValuePair<Type, Type>(genericTypeArguments[0], genericTypeArguments[1]));
                if (_doubleArgumentConstructedTypes.ContainsKey(kvp))
                {
                    return _doubleArgumentConstructedTypes[kvp];
                }

                Type ret = MakeConstructedType2(genericTypeDefinition, genericTypeArguments);
                _doubleArgumentConstructedTypes[kvp] = ret;
                return ret;
            }
            else
            {
                throw new NotImplementedException();
            }
        }

        private static Type MakeConstructedType2(Type genericTypeDefinition, IList<Type> genericTypeArguments)
        {
            if (genericTypeDefinition.GenericTypeArguments.Count != genericTypeArguments.Count)
            {
                throw new InvalidOperationException("incorrect number of generic type arguments");
            }

            if (genericTypeDefinition is ISystemType)
            {
                bool system = true;
                foreach (Type arg in genericTypeArguments)
                {
                    if (!(arg is ISystemType))
                    {
                        system = false;
                        break;
                    }
                }

                if (system)
                {
                    List<System.Type> args = new List<System.Type>();
                    foreach (Type arg in genericTypeArguments)
                    {
                        args.Add(((ISystemType)arg).InternalType);
                    }

                    return SystemType.GetSystemType(((ISystemType)genericTypeDefinition).InternalType.MakeGenericType(args.ToArray()));
                }
            }

            Type t = null;

            //throw new NotImplementedException();
            if (genericTypeDefinition is Class)
            {
                t = (Class)genericTypeDefinition.Clone();
            }
            else if (genericTypeDefinition is Interface)
            {
                t = (Interface)genericTypeDefinition.Clone();
            }
            else if (genericTypeDefinition is Struct)
            {
                t = (Struct)genericTypeDefinition.Clone();
            }
            else if (genericTypeDefinition is EnumType)
            {
                t = (EnumType)genericTypeDefinition.Clone();
            }
            else
            {
                throw new NotImplementedException();
            }

            t.GenericTypeArguments.Clear();

            foreach (Type arg in genericTypeArguments)
            {
                t.GenericTypeArguments.Add(arg);
            }

            return t;
        }

        public Type()
        {
            //_genericTypeParameters = new GenericTypeParameterCollection();

            _methods = new TypeMethodChildrenCollection(this);
            _properties = new TypePropertyChildrenCollection(this);
            _events = new TypeEventChildrenCollection(this);
            _fields = new TypeFieldChildrenCollection(this);

            _constructors = new TypeConstructorChildrenCollection(this);

            _nestedTypes = new TypeTypeParentChildrenCollection(this);
        }

        public override void Dispose()
        {
            _methods.Dispose();
            _properties.Dispose();
            _events.Dispose();
            _fields.Dispose();

            _genericTypeArguments.Clear();
            //_genericTypeArguments.Dispose();

            _constructors.Dispose();

            base.Dispose();
        }

        //public override ProjectElement BeginClone()
        //{
        //    return base.BeginClone();
        //}
        public override ProjectElement Clone()
        {
            Type dest = (Type)base.Clone();

            CloneType(dest, this);

            return dest;
        }

        protected static void CloneType(Type dest, Type source)
        {
            dest.Description = source.Description;

            foreach (Event ee in source.Events)
            {
                dest.Events.Add((Event)ee.Clone());
            }
            foreach (Field f in source.Fields)
            {
                dest.Fields.Add((Field)f.Clone());
            }
            //foreach (GenericTypeParameter gtp in source.GenericTypeParameters)
            //{
            //    dest.GenericTypeParameters.Add((GenericTypeParameter)gtp.Clone());
            //}
            foreach (Method m in source.Methods)
            {
                dest.Methods.Add((Method)m.Clone());
            }
            dest.Name = source.Name;
            foreach (Property p in source.Properties)
            {
                dest.Properties.Add((Property)p.Clone());
            }
            dest.Visibility = source.Visibility;
        }

        //public virtual void Serialize(SerializationContext ser)
        //{
        //    ser.WriteLine(Name);
        //    ser.WriteLine(Description);
        //    ser.WriteLine(Visibility.ToString());

        //    SerializeMethods(ser);
        //    SerializeProperties(ser);
        //    SerializeEvents(ser);
        //    SerializeFields(ser);
        //    SerializeGenericTypeParameters(ser);

        //    InternalSerialize(ser);
        //}

        //protected virtual void SerializeFields(SerializationContext ser)
        //{
        //    ser.WriteLine(Fields.Count.ToString());
        //    foreach (Field field in Fields)
        //    {
        //        ser.WriteLine(ser.GetIdFromObject(field).ToString());
        //    }
        //}

        //protected virtual void SerializeEvents(SerializationContext ser)
        //{
        //    ser.WriteLine(Events.Count.ToString());
        //    foreach (Event ev in Events)
        //    {
        //        ser.WriteLine(ser.GetIdFromObject(ev).ToString());
        //    }
        //}

        //protected virtual void SerializeProperties(SerializationContext ser)
        //{
        //    ser.WriteLine(Properties.Count.ToString());
        //    foreach (Property prop in Properties)
        //    {
        //        ser.WriteLine(ser.GetIdFromObject(prop).ToString());
        //    }
        //}

        //protected virtual void SerializeMethods(SerializationContext ser)
        //{
        //    ser.WriteLine(Methods.Count.ToString());
        //    foreach (Method method in Methods)
        //    {
        //        ser.WriteLine(ser.GetIdFromObject(method).ToString());
        //    }
        //}

        //public virtual void Deserialize(DeserializationContext des)
        //{
        //    StringEnumerator lines = des.GetLines();

        //    Methods.Clear();
        //    Properties.Clear();
        //    Events.Clear();
        //    Fields.Clear();
        //    TypeArguments.Clear();

        //    Name = lines.GetNext();
        //    Description = lines.GetNext();
        //    Visibility = (TypeVisibility)Enum.Parse(typeof(TypeVisibility), lines.GetNext());

        //    DeserializeMethods(des, lines);
        //    DeserializeProperties(des, lines);
        //    DeserializeEvents(des, lines);
        //    DeserializeFields(des, lines);
        //    DeserializeGenericTypeParameters(des, lines);

        //    InternalDeserialize(des, lines);
        //}

        //protected virtual void DeserializeMethods(DeserializationContext des, StringEnumerator lines)
        //{
        //    int i;
        //    int j;

        //    j = int.Parse(lines.GetNext());
        //    for (i = 0; i < j; i++)
        //    {
        //        Methods.Add((Method)des.GetObjectFromId(int.Parse(lines.GetNext())));
        //    }
        //}

        //protected virtual void DeserializeProperties(DeserializationContext des, StringEnumerator lines)
        //{
        //    int i;
        //    int j;

        //    j = int.Parse(lines.GetNext());
        //    for (i = 0; i < j; i++)
        //    {
        //        Properties.Add((Property)des.GetObjectFromId(int.Parse(lines.GetNext())));
        //    }
        //}

        //protected virtual void DeserializeEvents(DeserializationContext des, StringEnumerator lines)
        //{
        //    int i;
        //    int j;

        //    j = int.Parse(lines.GetNext());
        //    for (i = 0; i < j; i++)
        //    {
        //        Events.Add((Event)des.GetObjectFromId(int.Parse(lines.GetNext())));
        //    }
        //}

        //protected virtual void DeserializeFields(DeserializationContext des, StringEnumerator lines)
        //{
        //    int i;
        //    int j;

        //    j = int.Parse(lines.GetNext());
        //    for (i = 0; i < j; i++)
        //    {
        //        Fields.Add((Field)des.GetObjectFromId(int.Parse(lines.GetNext())));
        //    }
        //}

        public virtual GenericTypeArgumentCollection GenericTypeArguments
        {
            get { return _genericTypeArguments; }
            protected set { _genericTypeArguments = value; }
        }

        private TypeConstructorChildrenCollection _constructors;
        public virtual TypeConstructorChildrenCollection Constructors
        {
            get { return _constructors; }
            protected set { _constructors = value; }
        }

        public virtual string Name
        {
            get
            {
                return _name;
            }
            set
            {
                if (_name != value)
                {
                    OnNameChanging(new EventArgs());

                    _name = value;

                    OnNameChanged(new EventArgs());
                }
            }
        }

        public virtual string Description
        {
            get
            {
                return _description;
            }
            set
            {
                if (Description != value)
                {
                    _description = value;
                }
            }
        }

        public virtual Namespace ParentNamespace
        {
            get
            {
                return _parentNamespace;
            }
            set
            {
                if (_parentNamespace != value)
                {
                    if (_parentNamespace != null)
                    {
                        _parentNamespace.Types.Remove(this);
                    }
                    _parentNamespace = value;
                    if (_parentNamespace != null)
                    {
                        _parentNamespace.Types.Add(this);
                    }
                }
            }
        }


        public virtual string NamespaceName
        {
            get
            {
                if (ParentNamespace != null)
                {
                    return ParentNamespace.CalcExpression();
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        public virtual bool IsPrimitive
        {
            get { return false; }
        }


        public virtual TypeVisibility Visibility
        {
            get
            {
                return _visibility;
            }
            set
            {
                if (_visibility != value)
                {
                    _visibility = value;
                }
            }
        }

        private bool _isSealed;
        public virtual bool IsSealed
        {
            get { return _isSealed; }
            set { _isSealed = value; }
        }

        private bool _isAbstract;
        public virtual bool IsAbstract
        {
            get { return _isAbstract; }
            set { _isAbstract = value; }
        }

        private bool _isStatic;
        public virtual bool IsStatic
        {
            get { return _isStatic; }
            set { _isStatic = value; }
        }

        public virtual TypeFieldChildrenCollection Fields
        {
            get
            {
                return _fields;
            }
            protected set
            {
                _fields = value;
            }

        }
        public Field GetFieldByName(string fieldName)
        {
            foreach (Field field in Fields)
            {
                if (field.Name == fieldName)
                {
                    return field;
                }
            }

            return null;
        }

        public virtual TypeMethodChildrenCollection Methods
        {
            get
            {
                return _methods;
            }
            protected set
            {
                _methods = value;
            }
        }

        private string StringFromMethodName(Method method)
        {
            return method.Name;
        }
        public Method GetMethodByName(string methodName, params Build.Type[] parameterTypes)
        {
            List<Method> _methods = new List<Method>(Methods);
            List<string> _methodNames = _methods.ConvertAll<string>(StringFromMethodName);

            foreach (Method method in Methods)
            {
                if (method.Name == methodName)
                {
                    Debug.WriteLine("Type.GetMethod needs to check parameterTypes");
                    return method;
                }
            }

            return null;
        }

        public virtual TypeEventChildrenCollection Events
        {
            get
            {
                return _events;
            }
            protected set
            {
                _events = value;
            }
        }

        public virtual TypePropertyChildrenCollection Properties
        {
            get
            {
                return _properties;
            }
            protected set
            {
                _properties = value;
            }
        }

        public Property GetPropertyByName(string propertyName)
        {
            foreach (Property prop in Properties)
            {
                if (prop.Name == propertyName)
                {
                    return prop;
                }
            }

            return null;
        }

        public override Project ParentProject
        {
            get
            {
                if (ParentNamespace == null)
                {
                    return null;
                }

                return ParentNamespace.ParentProject;
            }
        }

        public virtual event EventHandler NameChanging;
        public virtual event EventHandler NameChanged;

        protected virtual void OnNameChanged(EventArgs eventArgs)
        {
            if (NameChanged != null)
            {
                NameChanged(this, eventArgs);
            }
        }

        protected virtual void OnNameChanging(EventArgs eventArgs)
        {
            if (NameChanging != null)
            {
                NameChanging(this, eventArgs);
            }
        }

        //protected virtual void InternalDeserialize(DeserializationContext des, StringEnumerator lines)
        //{
        //}

        //protected virtual void InternalSerialize(SerializationContext ser)
        //{
        //}

        //protected virtual void DeserializeGenericTypeParameters(DeserializationContext des, StringEnumerator lines)
        //{
        //    int i;
        //    int count;
        //    GenericTypeArgumentCollection args = new GenericTypeArgumentCollection();
        //    count = int.Parse(lines.GetNext());
        //    for (i = 0; i < count; i++)
        //    {
        //        args.Add((Type)des.GetObjectFromId(int.Parse(lines.GetNext())));
        //    }
        //    TypeArguments.Clear();
        //    foreach (Type arg in args)
        //    {
        //        TypeArguments.Add(arg);
        //    }
        //}

        //protected virtual void SerializeGenericTypeParameters(SerializationContext ser)
        //{
        //    ser.WriteLine(TypeArguments.Count.ToString());
        //    int i;
        //    for (i = 0; i < TypeArguments.Count; i++)
        //    {
        //        ser.WriteLine(ser.GetIdFromObject(TypeArguments[i]).ToString());
        //    }
        //}

        public virtual Method FindDisposer()
        {
            foreach (Method m in Methods)
            {
                if (m.Name == "Dispose" &&
                    m.ReturnType == SystemTypes.Void &&
                    m.Parameters.Count < 1)
                {
                    return m;
                }
            }

            return null;
        }

        public virtual Method GenerateDisposer()
        {
            Method ret = FindDisposer();

            if (ret != null) { return ret; }

            //if (!InterfaceInheritances.Contains(SystemType.GetSystemType2(typeof(IDisposable))))
            //{
            //    InterfaceInheritances.Add(SystemType.GetSystemType2(typeof(IDisposable))));
            //}

            ret = new Method();
            ret.Name = "Dispose";
            ret.IsVirtual = true;
            ret.Accessibility = MemberAccessibility.Public;
            Methods.Add(ret);

            return ret;
        }

        public Method FindFirstMethod(string name)
        {
            foreach (Method m in FindMethods(name))
            {
                return m;
            }

            return null;
        }

        public IEnumerable<Method> FindMethods(string name)
        {
            return FindMethods(name, false);
        }

        public IEnumerable<Method> FindMethods(string name, bool ignoreCase)
        {
            List<Method> methods = new List<Method>();

            foreach (Method m in Methods)
            {
                if (string.Compare(name, m.Name, ignoreCase) == 0)
                {
                    methods.Add(m);
                }
            }

            return methods;
        }


        public Property FindFirstProperty(string name)
        {
            foreach (Property p in FindProperties(name))
            {
                return p;
            }

            return null;
        }

        public IEnumerable<Property> FindProperties(string name)
        {
            return FindProperties(name, false);
        }

        public IEnumerable<Property> FindProperties(string name, bool ignoreCase)
        {
            List<Property> properties = new List<Property>();

            foreach (Property p in Properties)
            {
                if (string.Compare(name, p.Name, ignoreCase) == 0)
                {
                    properties.Add(p);
                }
            }

            return properties;
        }

        //private TypeInterfaceParentChildrenCollection _interfaces;
        //public TypeInterfaceParentChildrenCollection Interfaces
        //{
        //    get { return _interfaces; }
        //}

        private Class _baseClass;
        public virtual Class BaseClass
        {
            get
            {
                return _baseClass;
            }
            set
            {
                _baseClass = value;
            }
        }

        private ICollection<Interface> _inheritedInterfaces = new Set<Interface>();
        public virtual ICollection<Interface> InheritedInterfaces
        {
            get { return _inheritedInterfaces; }
            protected set { _inheritedInterfaces = value; }
        }

        private StaticConstructor _staticConstructor;
        public virtual StaticConstructor StaticConstructor
        {
            get
            {
                return _staticConstructor;
            }
            set
            {
                if (_staticConstructor != value)
                {
                    StaticConstructor temp = _staticConstructor;

                    SetStaticConstructor(value);

                    if (temp != null)
                    {
                        temp.ParentType = null;
                    }

                    if (_staticConstructor != null)
                    {
                        _staticConstructor.ParentType = this;
                    }
                }
            }
        }

        protected void SetStaticConstructor(StaticConstructor value)
        {
            _staticConstructor = value;
        }

        private GenericTypeArgumentCollection _genericTypeArguments = new GenericTypeArgumentCollection();
        private Namespace _parentNamespace;
        private TypeFieldChildrenCollection _fields;
        private TypeMethodChildrenCollection _methods;
        private TypeEventChildrenCollection _events;
        private TypePropertyChildrenCollection _properties;
        private string _name;
        private string _description;
        private TypeVisibility _visibility;

        #region IComparable<Type> Members

        public int CompareTo(Type other)
        {
            return Name.CompareTo(other.Name);

            //generic type parameters, etc.
        }

        #endregion

        private TypeTypeParentChildrenCollection _nestedTypes;
        public TypeTypeParentChildrenCollection NestedTypes
        {
            get { return _nestedTypes; }
        }

        private Type _parentType;
        public Type ParentType
        {
            get { return _parentType; }
            set
            {
                if (value != _parentType)
                {
                    if (_parentType != null)
                    {
                        _parentType.NestedTypes.Remove(this);
                    }

                    _parentType = value;

                    if (_parentType != null)
                    {
                        _parentType.NestedTypes.Add(this);
                    }
                }
            }
        }
    }
}
