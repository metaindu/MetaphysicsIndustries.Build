
/*****************************************************************************
 *                                                                           *
 *  CallMethodIndirectIlStatement.cs                                         *
 *  12 April 2007                                                            *
 *  Date Generated: 7 June 2008                                              *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "call method indirect il il".                  *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class CallMethodIndirectIlStatement : IlStatement
	{
		public CallMethodIndirectIlStatement()
		{
		}

		public CallMethodIndirectIlStatement(Method initialMethod)
		{

			Method = initialMethod;
		}


		public override ProjectElement Clone()
		{
			CallMethodIndirectIlStatement dest = (CallMethodIndirectIlStatement)base.Clone();
			CloneCallMethodIndirectIlStatement(dest, this);
			return dest;
		}

		public virtual Method Method
		{
			get
			{
				return _method;
			}

			set
			{
				if (_method != value)
				{
					OnMethodChanging(new EventArgs());

					_method = value;

					OnMethodChanged(new EventArgs());
				}
			}
		}
		public override byte IlByte
		{
			get
			{
				return 0x29;
			}
		}

		public virtual event EventHandler MethodChanging;
		public virtual event EventHandler MethodChanged;

		protected static void CloneCallMethodIndirectIlStatement(CallMethodIndirectIlStatement dest, CallMethodIndirectIlStatement source)
		{
			dest.Method = source.Method;
		}

		protected virtual void OnMethodChanging(EventArgs e)
		{
			if (MethodChanging != null)
			{
				MethodChanging(this, e);
			}
		}
		protected virtual void OnMethodChanged(EventArgs e)
		{
			if (MethodChanged != null)
			{
				MethodChanged(this, e);
			}
		}
		private Method _method;

	}
}


