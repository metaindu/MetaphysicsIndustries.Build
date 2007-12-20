
/*****************************************************************************
 *                                                                           *
 *  MethodCallExpression.cs                                                  *
 *  12 April 2007                                                            *
 *  Date Generated: 17 December 2007                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "method call expression expression".           *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class MethodCallExpression : Expression, IExpressionContainer
	{
		public MethodCallExpression()
		{
		}

		public MethodCallExpression(Expression initialValue, Method initialMemberMethod)
		{
			_value = initialValue;
			_memberMethod = initialMemberMethod;
		}

		public override void Dispose()
		{
			_arguments.Clear();
			_arguments = null;
		}

		public virtual Expression Value
		{
			get
			{
				return _value;
			}

			set
			{
				if (_value != value)
				{
					OnValueChanging(new EventArgs());

					if (Value != null) { Value.ParentExpressionContainer = null;
					} if (value != null) { value.ParentExpressionContainer = this;
					};
					_value = value;

					OnValueChanged(new EventArgs());
				}
			}
		}
		public virtual Method MemberMethod
		{
			get
			{
				return _memberMethod;
			}

			set
			{
				if (_memberMethod != value)
				{
					OnMemberMethodChanging(new EventArgs());

					_memberMethod = value;

					OnMemberMethodChanged(new EventArgs());
				}
			}
		}
		public virtual List<Expression> Arguments
		{
			get
			{
				return _arguments;
			}
		}

		public virtual event EventHandler ValueChanging;
		public virtual event EventHandler ValueChanged;
		public virtual event EventHandler MemberMethodChanging;
		public virtual event EventHandler MemberMethodChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(this.Value).ToString());
			ser.WriteLine(ser.GetIdFromObject(this.MemberMethod).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Value = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
			MemberMethod = (Method)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

		protected virtual void OnValueChanging(EventArgs e)
		{
			if (ValueChanging != null)
			{
				ValueChanging(this, e);
			}
		}
		protected virtual void OnValueChanged(EventArgs e)
		{
			if (ValueChanged != null)
			{
				ValueChanged(this, e);
			}
		}
		protected virtual void OnMemberMethodChanging(EventArgs e)
		{
			if (MemberMethodChanging != null)
			{
				MemberMethodChanging(this, e);
			}
		}
		protected virtual void OnMemberMethodChanged(EventArgs e)
		{
			if (MemberMethodChanged != null)
			{
				MemberMethodChanged(this, e);
			}
		}
		private Expression _value;
		private Method _memberMethod;
		private List<Expression> _arguments = new List<Expression>();

	}
}


