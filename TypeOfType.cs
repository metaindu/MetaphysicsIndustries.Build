
/*****************************************************************************
 *                                                                           *
 *  TypeOfType.cs                                                            *
 *  9 June 2007                                                              *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A Type subclass that references other Type objects.                      *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
	public class TypeOfType : Type
	{
		public TypeOfType() : this(null)
		{
		}

		public TypeOfType(Type type)
		{
		}

        //public override ProjectElement BeginClone()
        //{
        //    return base.BeginClone();
        //}
        public override ProjectElement Clone()
        {
            return base.Clone();
        }

        //public  void Dispose()
        //{
			
        //}

		public Type ReferencedType
		{
			get
			{
				return _type;
			}
			set
			{
                if (_type != value)
				{
					_type = value;
				}
			}
		}

        //public override string NameForRvalue
        //{
        //    get
        //    {
        //        return ReferencedType.NameForRvalue;
        //    }
        //}

        public override string Name
		{
			get
			{
                if (ReferencedType != null)
                {
                    return ReferencedType.Name;
                }
                else
                {
                    return string.Empty;
                }
			}
		}

        public override string NamespaceName
		{
			get
			{
				return ReferencedType.NamespaceName;
			}
		}

        //protected override void InternalDeserialize(DeserializationContext des, StringEnumerator lines)
        //{
        //    ReferencedType = ((des.GetObjectFromId(int.Parse(lines.GetNext()))) as Type);
        //}

        //protected override void InternalSerialize(SerializationContext ser)
        //{
        //    ser.WriteLine(ser.GetIdFromObject(ReferencedType).ToString());
        //}

		private  Build.Type _type;
	}
}
