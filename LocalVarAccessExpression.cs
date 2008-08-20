
/*****************************************************************************
 *                                                                           *
 *  LocalVarAccessExpression.cs                                              *
 *  12 April 2007                                                            *
 *  Date Generated: 7 June 2008                                              *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "local var access expression expression".      *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class LocalVarAccessExpression : Expression
	{
		public LocalVarAccessExpression()
		{
		}

		public LocalVarAccessExpression(LocalVar initialVariable)
		{

			Variable = initialVariable;
		}

		public override void Dispose()
		{

            base.Dispose();
		}

		public override ProjectElement Clone()
		{
			LocalVarAccessExpression dest = (LocalVarAccessExpression)base.Clone();
			CloneLocalVarAccessExpression(dest, this);
			return dest;
		}

		public virtual LocalVar Variable
		{
			get
			{
				return _variable;
			}

			set
			{
				if (_variable != value)
				{
					OnVariableChanging(new EventArgs());

					_variable = value;

					OnVariableChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler VariableChanging;
		public virtual event EventHandler VariableChanged;

		protected static void CloneLocalVarAccessExpression(LocalVarAccessExpression dest, LocalVarAccessExpression source)
		{
			dest.Variable = source.Variable;
		}

		protected virtual void OnVariableChanging(EventArgs e)
		{
			if (VariableChanging != null)
			{
				VariableChanging(this, e);
			}
		}
		protected virtual void OnVariableChanged(EventArgs e)
		{
			if (VariableChanged != null)
			{
				VariableChanged(this, e);
			}
		}
		private LocalVar _variable;

	}
}


