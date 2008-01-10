
/*****************************************************************************
 *                                                                           *
 *  InitializeObjectIlStatement.cs                                           *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents an "initialize object il il".                    *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class InitializeObjectIlStatement : IlStatement
	{
		public InitializeObjectIlStatement()
		{
		}

		public InitializeObjectIlStatement(Type initialType)
		{
			_type = initialType;
		}


		public override ProjectElement Clone()
		{
			InitializeObjectIlStatement dest = (InitializeObjectIlStatement)base.Clone();
			CloneInitializeObjectIlStatement(dest, this);
			return dest;
		}

		public override bool IsExtended
		{
			get
			{
				return true;
			}
		}
		public override byte IlByte
		{
			get
			{
				return 0x15;
			}
		}
		public virtual Type Type
		{
			get
			{
				return _type;
			}

			set
			{
				if (_type != value)
				{
					OnTypeChanging(new EventArgs());

					_type = value;

					OnTypeChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler TypeChanging;
		public virtual event EventHandler TypeChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(Type).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Type = (Type)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

		protected static void CloneInitializeObjectIlStatement(InitializeObjectIlStatement dest, InitializeObjectIlStatement source)
		{
			dest.Type = source.Type;
		}

		protected virtual void OnTypeChanging(EventArgs e)
		{
			if (TypeChanging != null)
			{
				TypeChanging(this, e);
			}
		}
		protected virtual void OnTypeChanged(EventArgs e)
		{
			if (TypeChanged != null)
			{
				TypeChanged(this, e);
			}
		}
		private Type _type;

	}
}


