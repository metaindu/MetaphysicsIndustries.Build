
/*****************************************************************************
 *                                                                           *
 *  LoadArgumentIlStatement.cs                                               *
 *  12 April 2007                                                            *
 *  Date Generated: 7 June 2008                                              *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "load argument il il".                         *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class LoadArgumentIlStatement : IlStatement
	{
		public LoadArgumentIlStatement()
		{
		}

		public LoadArgumentIlStatement(ushort initialArgument)
		{

			Argument = initialArgument;
		}


		public override byte[] GetExtraBytes(CilRenderingManager man)
		{
			if (Argument < 256){return man.RenderUInt8(Argument);
			}else{return man.RenderUInt16(Argument);
			};
		}

		public override ProjectElement Clone()
		{
			LoadArgumentIlStatement dest = (LoadArgumentIlStatement)base.Clone();
			CloneLoadArgumentIlStatement(dest, this);
			return dest;
		}

		public virtual ushort Argument
		{
			get
			{
				return _argument;
			}

			set
			{
				if (_argument != value)
				{
					OnArgumentChanging(new EventArgs());

					_argument = value;

					OnArgumentChanged(new EventArgs());
				}
			}
		}
		public override byte IlByte
		{
			get
			{
				if (Argument == 0) { return 0x02;
				}else if (Argument == 1) { return 0x03;
				}else if (Argument == 1) { return 0x03;
				}else if (Argument == 1) { return 0x03;
				}else if (Argument < 256) { return 0x0E;
				}else { return 0x09;
				};
			}
		}
		public override bool IsExtended
		{
			get
			{
				return (Argument > 255);
			}
		}
		public override bool HasExtraBytes
		{
			get
			{
				 return (Argument > 3);
			}
		}

		public virtual event EventHandler ArgumentChanging;
		public virtual event EventHandler ArgumentChanged;

		protected static void CloneLoadArgumentIlStatement(LoadArgumentIlStatement dest, LoadArgumentIlStatement source)
		{
			dest.Argument = source.Argument;
		}

		protected virtual void OnArgumentChanging(EventArgs e)
		{
			if (ArgumentChanging != null)
			{
				ArgumentChanging(this, e);
			}
		}
		protected virtual void OnArgumentChanged(EventArgs e)
		{
			if (ArgumentChanged != null)
			{
				ArgumentChanged(this, e);
			}
		}
		private ushort _argument;

	}
}


