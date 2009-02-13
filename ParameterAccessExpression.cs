
/*****************************************************************************
 *                                                                           *
 *  ParameterAccessExpression.cs                                             *
 *  12 April 2007                                                            *
 *  Date Generated: 9 February 2009                                          *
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



namespace MetaphysicsIndustries.Build
{
	public class ParameterAccessExpression : Expression
	{
		public ParameterAccessExpression()
		{
		}

		public ParameterAccessExpression(Parameter initialParam)
		{

			Param = initialParam;
		}

		public override void Dispose()
		{

            base.Dispose();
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


