
/*****************************************************************************
 *                                                                           *
 *  ArrayElementAccessExpression.cs                                          *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents an "array element access expression              *
 *    expression".                                                           *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class ArrayElementAccessExpression : Expression, IExpressionContainer
	{
		public ArrayElementAccessExpression()
		{
		}

		public ArrayElementAccessExpression(Expression initialValue, Expression initialIndex)
		{
			_value = initialValue;
			_index = initialIndex;
		}

		public override void Dispose()
		{
		}

		public override ProjectElement Clone()
		{
			ArrayElementAccessExpression dest = (ArrayElementAccessExpression)base.Clone();
			CloneArrayElementAccessExpression(dest, this);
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
		public virtual Expression Index
		{
			get
			{
				return _index;
			}

			set
			{
				if (_index != value)
				{
					OnIndexChanging(new EventArgs());

					if (Index != null) { Index.ParentExpressionContainer = null;
					} if (value != null) { value.ParentExpressionContainer = this;
					};
					_index = value;

					OnIndexChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler ValueChanging;
		public virtual event EventHandler ValueChanged;
		public virtual event EventHandler IndexChanging;
		public virtual event EventHandler IndexChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(Value).ToString());
			ser.WriteLine(ser.GetIdFromObject(Index).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Value = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
			Index = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

		protected static void CloneArrayElementAccessExpression(ArrayElementAccessExpression dest, ArrayElementAccessExpression source)
		{
			if (source.Value != null){;
			dest.Value = (Expression)source.Value.Clone();
			};
			if (source.Index != null){;
			dest.Index = (Expression)source.Index.Clone();
			};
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
		protected virtual void OnIndexChanging(EventArgs e)
		{
			if (IndexChanging != null)
			{
				IndexChanging(this, e);
			}
		}
		protected virtual void OnIndexChanged(EventArgs e)
		{
			if (IndexChanged != null)
			{
				IndexChanged(this, e);
			}
		}
		private Expression _value;
		private Expression _index;

	}
}


