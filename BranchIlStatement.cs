
/*****************************************************************************
 *                                                                           *
 *  BranchIlStatement.cs                                                     *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "branch il il".                                *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public partial class BranchIlStatement : IlStatement
	{
		public BranchIlStatement()
		{
		}

		public BranchIlStatement(IlStatement initialTarget)
		{
			_target = initialTarget;
		}


		public override byte GetIlByte(CilRenderingManager man)
		{
			return GetIsShort(man) ? ShortIlByte : LongIlByte;
		}

		public override ProjectElement Clone()
		{
			BranchIlStatement dest = (BranchIlStatement)base.Clone();
			CloneBranchIlStatement(dest, this);
			return dest;
		}

		public virtual IlStatement Target
		{
			get
			{
				return _target;
			}

			set
			{
				if (_target != value)
				{
					OnTargetChanging(new EventArgs());

					_target = value;

					OnTargetChanged(new EventArgs());
				}
			}
		}
		public virtual byte ShortIlByte
		{
			get
			{
				return 0x2B;
			}
		}
		public virtual byte LongIlByte
		{
			get
			{
				return 0x38;
			}
		}
		public override byte IlByte
		{
			get
			{
				return LongIlByte;
			}
		}
		public override bool HasExtraBytes
		{
			get
			{
				return true;
			}
		}

		public virtual event EventHandler TargetChanging;
		public virtual event EventHandler TargetChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(Target).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Target = (IlStatement)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

		protected static void CloneBranchIlStatement(BranchIlStatement dest, BranchIlStatement source)
		{
			dest.Target = source.Target;
		}

		protected virtual void OnTargetChanging(EventArgs e)
		{
			if (TargetChanging != null)
			{
				TargetChanging(this, e);
			}
		}
		protected virtual void OnTargetChanged(EventArgs e)
		{
			if (TargetChanged != null)
			{
				TargetChanged(this, e);
			}
		}
		private IlStatement _target;

	}
}


