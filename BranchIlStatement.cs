
/*****************************************************************************
 *                                                                           *
 *  BranchIlStatement.cs                                                     *
 *  12 April 2007                                                            *
 *  Date Generated: 13 September 2007                                        *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "branch il il".                                *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{

	public class BranchIlStatement : IlStatement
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

		public virtual bool GetIsShort(CilRenderingManager man)
		{
			if (Target == null){return false;
			}int dist;
			dist = man.GetStatementLocation(Target) - man.GetStatementLocation(this);
			return (dist <= 127 && dist >= -128);
		}

		public override byte[] GetExtraBytes(CilRenderingManager man)
		{
			int dist;
			dist = man.GetStatementLocation(Target) - man.GetStatementLocation(this);
			if (GetIsShort(man)){return man.RenderInt8(dist);
			}else{return man.RenderInt32(dist);
			};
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
			ser.WriteLine(ser.GetIdFromObject(this.Target).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Target = (IlStatement)des.GetObjectFromId(int.Parse(lines.GetNext()));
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


