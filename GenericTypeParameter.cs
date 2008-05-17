
/*****************************************************************************
 *                                                                           *
 *  GenericTypeParameter.cs                                                  *
 *  30 May 2007                                                              *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class which represents one of the generic type parameters of a         *
 *    generic type definition (e.g. "T", "TKey", "TValue").                  *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
	public class GenericTypeParameter : Type
	{
		public GenericTypeParameter()
		{
			
		}

        //public override void Dispose()
        //{
			
        //}

        //public override ProjectElement BeginClone()
        //{
        //    return new GenericTypeParameter();
        //}

        public override ProjectElement Clone()
        {
            return base.Clone();
        }

        //public override string NameForDeclaration
        //{
        //    get { return Name; }
        //}
        //public override string NameForRvalue
        //{
        //    get { return Name; }
        //}

        //public virtual string Name
        //{
        //    get
        //    {
        //        return _name;
        //    }
        //    set
        //    {
        //        if (_name != value)
        //        {
        //            _name = value;
        //        }
        //    }
        //}

        public override string NamespaceName
		{
			get
			{
				return string.Empty;
			}
		}

        //protected override void InternalDeserialize(DeserializationContext des, StringEnumerator lines)
        //{
			
        //}

        //protected override void InternalSerialize(SerializationContext ser)
        //{
			
        //}

        //private  string _name;
	}
}
