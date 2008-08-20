
/*****************************************************************************
 *                                                                           *
 *  LoadStringIlStatement.cs                                                 *
 *  12 April 2007                                                            *
 *  Date Generated: 7 June 2008                                              *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "load string il il".                           *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class LoadStringIlStatement : IlStatement
	{
		public LoadStringIlStatement()
		{
		}

		public LoadStringIlStatement(string initialString)
		{

			String = initialString;
		}


		public override ProjectElement Clone()
		{
			LoadStringIlStatement dest = (LoadStringIlStatement)base.Clone();
			CloneLoadStringIlStatement(dest, this);
			return dest;
		}

		public override byte IlByte
		{
			get
			{
				return 0x72;
			}
		}
		public virtual string String
		{
			get
			{
				return _string;
			}

			set
			{
				if (_string != value)
				{
					OnStringChanging(new EventArgs());

					_string = value;

					OnStringChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler StringChanging;
		public virtual event EventHandler StringChanged;

		protected static void CloneLoadStringIlStatement(LoadStringIlStatement dest, LoadStringIlStatement source)
		{
			dest.String = source.String;
		}

		protected virtual void OnStringChanging(EventArgs e)
		{
			if (StringChanging != null)
			{
				StringChanging(this, e);
			}
		}
		protected virtual void OnStringChanged(EventArgs e)
		{
			if (StringChanged != null)
			{
				StringChanged(this, e);
			}
		}
		private string _string;

	}
}


