
/*****************************************************************************
 *                                                                           *
 *  ParameterAccessExpression.cs                                             *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "parameter access expression expression".      *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class ParameterAccessExpression : Expression
	{
		public ParameterAccessExpression()
		{
		}

		public ParameterAccessExpression(Parameter initialParam)
		{
			_param = initialParam;
		}

		public override void Dispose()
		{
		}

		public override ProjectElement Clone()
		{
			ParameterAccessExpression dest = (ParameterAccessExpression)base.Clone();
			CloneParameterAccessExpression(dest, this);
			return dest;
		}

		public virtual Parameter Param
		{
			get
			{
				return _param;
			}

			set
			{
				if (_param != value)
				{
					OnParamChanging(new EventArgs());

					_param = value;

					OnParamChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler ParamChanging;
		public virtual event EventHandler ParamChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(Param).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Param = (Parameter)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

		protected static void CloneParameterAccessExpression(ParameterAccessExpression dest, ParameterAccessExpression source)
		{
			dest.Param = source.Param;
		}

		protected virtual void OnParamChanging(EventArgs e)
		{
			if (ParamChanging != null)
			{
				ParamChanging(this, e);
			}
		}
		protected virtual void OnParamChanged(EventArgs e)
		{
			if (ParamChanged != null)
			{
				ParamChanged(this, e);
			}
		}
		private Parameter _param;

	}
}


