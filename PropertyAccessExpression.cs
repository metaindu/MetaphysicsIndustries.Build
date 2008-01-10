
/*****************************************************************************
 *                                                                           *
 *  PropertyAccessExpression.cs                                              *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "property access expression expression".       *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class PropertyAccessExpression : Expression, IExpressionContainer
	{
		public PropertyAccessExpression()
		{
		}

		public PropertyAccessExpression(Expression initialValue, Property initialMemberProperty)
		{
			_value = initialValue;
			_memberProperty = initialMemberProperty;
		}

		public override void Dispose()
		{
		}

		public override ProjectElement Clone()
		{
			PropertyAccessExpression dest = (PropertyAccessExpression)base.Clone();
			ClonePropertyAccessExpression(dest, this);
			return dest;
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
		public virtual Property MemberProperty
		{
			get
			{
				return _memberProperty;
			}

			set
			{
				if (_memberProperty != value)
				{
					OnMemberPropertyChanging(new EventArgs());

					_memberProperty = value;

					OnMemberPropertyChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler ValueChanging;
		public virtual event EventHandler ValueChanged;
		public virtual event EventHandler MemberPropertyChanging;
		public virtual event EventHandler MemberPropertyChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(Value).ToString());
			ser.WriteLine(ser.GetIdFromObject(MemberProperty).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Value = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
			MemberProperty = (Property)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

		protected static void ClonePropertyAccessExpression(PropertyAccessExpression dest, PropertyAccessExpression source)
		{
			if (source.Value != null){;
			dest.Value = (Expression)source.Value.Clone();
			};
			dest.MemberProperty = source.MemberProperty;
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
		protected virtual void OnMemberPropertyChanging(EventArgs e)
		{
			if (MemberPropertyChanging != null)
			{
				MemberPropertyChanging(this, e);
			}
		}
		protected virtual void OnMemberPropertyChanged(EventArgs e)
		{
			if (MemberPropertyChanged != null)
			{
				MemberPropertyChanged(this, e);
			}
		}
		private Expression _value;
		private Property _memberProperty;

	}
}


