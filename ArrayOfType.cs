
/*****************************************************************************
 *                                                                           *
 *  ArrayOfType.cs                                                           *
 *  7 July 2007                                                              *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A type that represents an array of elements of some other type.          *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class ArrayOfType : Build.Type
	{
        //public static ArrayOfType GetArrayOfType(System.Type type)
        //{
        //    Build.Type buildType = SystemType.GetSystemType2(type);

        //    return GetArrayOfType(buildType);
        //}

        public static ArrayOfType GetArrayOfType(Build.Type type)
        {
            if (ArrayOfTypes.ContainsKey(type))
            {
                return ArrayOfTypes[type];
            }

            return new ArrayOfType(type);
        }

        private static Dictionary<Build.Type, ArrayOfType> _arrayOfTypes = new Dictionary<Type, ArrayOfType>();
        protected static Dictionary<Build.Type, ArrayOfType> ArrayOfTypes
        {
            get { return _arrayOfTypes; }
        }


        public ArrayOfType()
        {
            _elementType = null;
        }

		protected ArrayOfType(Build.Type elementType)
		{
			_elementType = elementType;
		}

        //public override ProjectElement BeginClone()
        //{
        //    return new ArrayOfType();
        //}
        public override ProjectElement Clone()
        {
            return GetArrayOfType((Type)ElementType.Clone());
            //return base.Clone();
        }

        public override string Name
		{
			get
			{
                return ElementType.Name + "[]";
			}
		}

        //public override string NameForDeclaration
        //{
        //    get
        //    {
        //        return NameForRvalue + "";
        //    }
        //}

		public virtual Type ElementType
		{
			get
			{
				return _elementType;
			}
			set
			{
                if (_elementType != value)
				{
                    _elementType = value;
				}
			}
		}

        //public override string NamespaceName
        //{
        //    get
        //    {
        //        return "cli";
        //    }
        //}

		private  Type _elementType;

        //protected override void InternalSerialize(MetaphysicsIndustries.Serialization.SerializationContext ser)
        //{
        //    ser.WriteLineId(ElementType);
        //}

        //protected override void InternalDeserialize(MetaphysicsIndustries.Serialization.DeserializationContext des, StringEnumerator lines)
        //{
        //    ElementType = (Type)des.GetObjectFromId(lines.GetNext());
        //}
	}
}
