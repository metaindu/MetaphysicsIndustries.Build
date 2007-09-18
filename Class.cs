
/*****************************************************************************
 *                                                                           *
 *  Class.cs                                                                 *
 *  22 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class containing information about an automatically-created class.     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
	public class Class : Type
	{
		public Class()
		{
			_automators = new ClassAutomatorChildrenCollection(this);
			_constructors = new TypeConstructorChildrenCollection(this);
		}

		public override void Dispose()
		{
			_automators.Clear();
			_automators.Dispose();
			_automators = null;

			_constructors.Clear();
			_constructors.Dispose();
			_constructors = null;

            _staticConstructor = null;
            _destructor = null;
            _base = null;

            base.Dispose();
		}

        public virtual BaseClassInheritance Base
		{
			get
			{
				return _base;
			}
			set
			{
                if (Base != value)
				{

                    _base = value;
					
				}
			}
		}

		public virtual Build.Destructor Destructor
		{
			get
			{
				return _destructor;
			}
			set
			{
                if (Destructor != value)
				{
					if (Destructor != null) { Destructor.ParentClass = null; }
                    _destructor = value;
					if (Destructor != null) { Destructor.ParentClass = this; }
				}
			}
		}

		public virtual Build.StaticConstructor StaticConstructor
		{
			get
			{
				return _staticConstructor;
			}
			set
			{
                if (StaticConstructor != value)
				{
					if (StaticConstructor != null) { StaticConstructor.ParentClass = null; }
                    _staticConstructor = value;
					if (StaticConstructor != null) { StaticConstructor.ParentClass = this; }
				}
			}
		}

		public virtual TypeConstructorChildrenCollection Constructors
		{
			get
			{
				return _constructors;
			}
		}

		public virtual ClassAutomatorChildrenCollection Automators
		{
			get
			{
				return _automators;
			}
		}

		protected override void InternalDeserialize(DeserializationContext des, StringEnumerator lines)
		{
			Automators.Clear();
			Constructors.Clear();

			StaticConstructor = (Build.StaticConstructor)des.GetObjectFromId(int.Parse(lines.GetNext()));
			Destructor = (Build.Destructor)des.GetObjectFromId(int.Parse(lines.GetNext()));
			Base = (BaseClassInheritance)des.GetObjectFromId(int.Parse(lines.GetNext()));

            DeserializeAutomators(des, lines);
            DeserializeConstructors(des, lines);
		}

        protected virtual void DeserializeConstructors(DeserializationContext des, StringEnumerator lines)
        {
            int i;
            int j;

            j = int.Parse(lines.GetNext());
            for (i = 0; i < j; i++)
            {
                Constructors.Add((Constructor)des.GetObjectFromId(int.Parse(lines.GetNext())));
            }
        }

        protected virtual void DeserializeAutomators(DeserializationContext des, StringEnumerator lines)
        {
            int i;
            int j;

			j = int.Parse(lines.GetNext());
			for (i = 0; i < j; i++)
			{
				Automators.Add((Automator)des.GetObjectFromId(int.Parse(lines.GetNext())));
			}
        }

		protected override void InternalSerialize(SerializationContext ser)
		{
            ser.WriteLineId(StaticConstructor);
            ser.WriteLineId(Destructor);
            ser.WriteLineId(Base);

            SerializeAutomators(ser);
            SerializeConstructors(ser);
		}

        protected virtual void SerializeConstructors(SerializationContext ser)
        {
            ser.WriteLine(Constructors.Count);
            foreach (Constructor constructor in Constructors)
            {
                ser.WriteLineId(constructor);
            }
        }

        protected virtual void SerializeAutomators(SerializationContext ser)
        {
            ser.WriteLine(Automators.Count);
            foreach (Automator automator in Automators)
            {
                ser.WriteLineId(automator);
            }
        }

        private StaticConstructor                   _staticConstructor;
        private BaseClassInheritance                _base;
        private Destructor                          _destructor;
        private TypeConstructorChildrenCollection   _constructors;
        private ClassAutomatorChildrenCollection    _automators;
	}
}
