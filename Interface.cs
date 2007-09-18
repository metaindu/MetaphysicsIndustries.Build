
/*****************************************************************************
 *                                                                           *
 *  Interface.cs                                                             *
 *  23 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class containing information about an automatically-created            *
 *    interface.                                                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
	public class Interface : Type
	{
		public Interface()
		{
			_interfaceinheritances = new InterfaceInterfaceInheritanceChildrenCollection(this);
		}

        public override void Dispose()
		{
            _interfaceinheritances.Clear();
			_interfaceinheritances.Dispose();
			_interfaceinheritances = null;
		}

        //public virtual bool IsPartial
        //{
        //    get
        //    {
        //        return _ispartial;
        //    }
        //    set
        //    {
        //        if (IsPartial != value)
        //        {
        //            _ispartial = value;
        //        }
        //    }
        //}

		public virtual InterfaceInterfaceInheritanceChildrenCollection InterfaceInheritances
		{
			get
			{
				return _interfaceinheritances;
			}
		}

		protected override void InternalDeserialize(DeserializationContext des, StringEnumerator lines)
		{
            InterfaceInheritances.Clear();

            DeserializeInterfaceInheritances(des, lines);
		}

        protected void DeserializeInterfaceInheritances(DeserializationContext des, StringEnumerator lines)
        {
            int i;
            int j;

            j = int.Parse(lines.GetNext());
            for (i = 0; i < j; i++)
            {
                InterfaceInheritances.Add((InterfaceInheritance)des.GetObjectFromId(int.Parse(lines.GetNext())));
            }
        }

		protected override void InternalSerialize(SerializationContext ser)
		{
            SerializeInterfaceInheritances(ser);
		}

        protected virtual void SerializeInterfaceInheritances(SerializationContext ser)
        {
            ser.WriteLine(InterfaceInheritances.Count);
            foreach (InterfaceInheritance ii in InterfaceInheritances)
            {
                ser.WriteLineId(ii);
            }
        }

        private InterfaceInterfaceInheritanceChildrenCollection _interfaceinheritances;
        //private bool _ispartial;
	}
}
