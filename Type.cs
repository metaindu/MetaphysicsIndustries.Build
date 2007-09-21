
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

namespace MetaphysicsIndustries.Build
{
    [Browsable(true)]
    [Editor("MetaphysicsIndustries.Build.TypeSelectionEditor",
                     typeof(System.Drawing.Design.UITypeEditor))]
    [TypeConverterAttribute("MetaphysicsIndustries.Build.TypeConverter")]
    public abstract class Type : ProjectElement, ISerializable, IDisposable
	{
		public Type()
		{
			_genericTypeParameters = new GenericTypeParameterCollection();

            _methods = new TypeMethodChildrenCollection(this);
            _properties = new TypePropertyChildrenCollection(this);
            _events = new TypeEventChildrenCollection(this);
            _fields = new TypeFieldChildrenCollection(this);
        }

		public virtual void Dispose()
		{
            _methods.Clear();
            _methods.Dispose();
            _methods = null;

            _properties.Clear();
            _properties.Dispose();
            _properties = null;

            _events.Clear();
            _events.Dispose();
            _events = null;

            _fields.Clear();
            _fields.Dispose();
            _fields = null;

            _genericTypeParameters.Clear();
            _genericTypeParameters.Dispose();
            _genericTypeParameters = null;
        }

		public virtual void Serialize(SerializationContext ser)
		{
            ser.WriteLine(Name);
            ser.WriteLine(Description);
            ser.WriteLine(Visibility.ToString());

            SerializeMethods(ser);
            SerializeProperties(ser);
            SerializeEvents(ser);
            SerializeFields(ser);
			SerializeGenericTypeParameters(ser);

			InternalSerialize(ser);
		}

        protected virtual void SerializeFields(SerializationContext ser)
        {
            ser.WriteLine(Fields.Count.ToString());
            foreach (Field field in Fields)
            {
                ser.WriteLine(ser.GetIdFromObject(field).ToString());
            }
        }

        protected virtual void SerializeEvents(SerializationContext ser)
        {
            ser.WriteLine(Events.Count.ToString());
            foreach (Event ev in Events)
            {
                ser.WriteLine(ser.GetIdFromObject(ev).ToString());
            }
        }

        protected virtual void SerializeProperties(SerializationContext ser)
        {
            ser.WriteLine(Properties.Count.ToString());
            foreach (Property prop in Properties)
            {
                ser.WriteLine(ser.GetIdFromObject(prop).ToString());
            }
        }

        protected virtual void SerializeMethods(SerializationContext ser)
        {
            ser.WriteLine(Methods.Count.ToString());
            foreach (Method method in Methods)
            {
                ser.WriteLine(ser.GetIdFromObject(method).ToString());
            }
        }

		public virtual Type Clone()
		{
			throw new NotImplementedException(/*__WCODESIG__*/);
		}

		public virtual void Deserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();

            Methods.Clear();
            Properties.Clear();
            Events.Clear();
            Fields.Clear();
            GenericTypeParameters.Clear();

            Name = lines.GetNext();
            Description = lines.GetNext();
            Visibility = (TypeVisibility)Enum.Parse(typeof(TypeVisibility), lines.GetNext());

            DeserializeMethods(des, lines);
            DeserializeProperties(des, lines);
            DeserializeEvents(des, lines);
            DeserializeFields(des, lines);
			DeserializeGenericTypeParameters(des, lines);

            InternalDeserialize(des, lines);
		}

        protected virtual void DeserializeMethods(DeserializationContext des, StringEnumerator lines)
        {
            int i;
            int j;

            j = int.Parse(lines.GetNext());
            for (i = 0; i < j; i++)
            {
                Methods.Add((Method)des.GetObjectFromId(int.Parse(lines.GetNext())));
            }
        }

        protected virtual void DeserializeProperties(DeserializationContext des, StringEnumerator lines)
        {
            int i;
            int j;

            j = int.Parse(lines.GetNext());
            for (i = 0; i < j; i++)
            {
                Properties.Add((Property)des.GetObjectFromId(int.Parse(lines.GetNext())));
            }
        }

        protected virtual void DeserializeEvents(DeserializationContext des, StringEnumerator lines)
        {
            int i;
            int j;

            j = int.Parse(lines.GetNext());
            for (i = 0; i < j; i++)
            {
                Events.Add((Event)des.GetObjectFromId(int.Parse(lines.GetNext())));
            }
        }

        protected virtual void DeserializeFields(DeserializationContext des, StringEnumerator lines)
        {
            int i;
            int j;

            j = int.Parse(lines.GetNext());
            for (i = 0; i < j; i++)
            {
                Fields.Add((Field)des.GetObjectFromId(int.Parse(lines.GetNext())));
            }
        }

		public virtual GenericTypeParameterCollection GenericTypeParameters
		{
			get
			{
				return _genericTypeParameters;
			}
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
                return _parentnamespace;
            }
            set
            {
                if (_parentnamespace != value)
                {
                    if (_parentnamespace != null)
                    {
                        _parentnamespace.Types.Remove(this);
                    }
                    _parentnamespace = value;
                    if (_parentnamespace != null)
                    {
                        _parentnamespace.Types.Add(this);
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

        public override Project ParentProject
        {
            get
            {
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

		protected virtual void InternalDeserialize(DeserializationContext des, StringEnumerator lines)
		{
		}

		protected virtual void InternalSerialize(SerializationContext ser)
		{
		}

		protected virtual void DeserializeGenericTypeParameters(DeserializationContext des, StringEnumerator lines)
		{
			int	i;
			int	count;
			GenericTypeParameterCollection	gtpc = new GenericTypeParameterCollection();
			count = int.Parse(lines.GetNext());
			for (i = 0; i < count; i++)
			{
				gtpc.Add((GenericTypeParameter)des.GetObjectFromId(int.Parse(lines.GetNext())));
			}
			_genericTypeParameters.Clear();
			foreach (GenericTypeParameter g in gtpc)
			{
				_genericTypeParameters.Add(g);
			}
		}

		protected virtual void SerializeGenericTypeParameters(SerializationContext ser)
		{
			ser.WriteLine(GenericTypeParameters.Count.ToString());
			int	i;
			for (i = 0; i < GenericTypeParameters.Count; i++)
			{
				ser.WriteLine(ser.GetIdFromObject(GenericTypeParameters[i]).ToString());
			}
		}

        private GenericTypeParameterCollection  _genericTypeParameters;
        private Namespace                       _parentnamespace;
        private TypeFieldChildrenCollection     _fields;
        private TypeMethodChildrenCollection    _methods;
        private TypeEventChildrenCollection     _events;
        private TypePropertyChildrenCollection  _properties;
        private string                          _name;
        private string                          _description;
        private TypeVisibility                  _visibility;
    }
}
