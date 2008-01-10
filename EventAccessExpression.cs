
/*****************************************************************************
 *                                                                           *
 *  EventAccessExpression.cs                                                 *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents an "event access expression expression".         *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class EventAccessExpression : Expression, IExpressionContainer
	{
		public EventAccessExpression()
		{
		}

		public EventAccessExpression(Expression initialValue, Event initialMemberEvent)
		{
			_value = initialValue;
			_memberEvent = initialMemberEvent;
		}

		public override void Dispose()
		{
		}

		public override ProjectElement Clone()
		{
			EventAccessExpression dest = (EventAccessExpression)base.Clone();
			CloneEventAccessExpression(dest, this);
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
		public virtual Event MemberEvent
		{
			get
			{
				return _memberEvent;
			}

			set
			{
				if (_memberEvent != value)
				{
					OnMemberEventChanging(new EventArgs());

					_memberEvent = value;

					OnMemberEventChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler ValueChanging;
		public virtual event EventHandler ValueChanged;
		public virtual event EventHandler MemberEventChanging;
		public virtual event EventHandler MemberEventChanged;

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(Value).ToString());
			ser.WriteLine(ser.GetIdFromObject(MemberEvent).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Value = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
			MemberEvent = (Event)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

		protected static void CloneEventAccessExpression(EventAccessExpression dest, EventAccessExpression source)
		{
			if (source.Value != null){;
			dest.Value = (Expression)source.Value.Clone();
			};
			dest.MemberEvent = source.MemberEvent;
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
		protected virtual void OnMemberEventChanging(EventArgs e)
		{
			if (MemberEventChanging != null)
			{
				MemberEventChanging(this, e);
			}
		}
		protected virtual void OnMemberEventChanged(EventArgs e)
		{
			if (MemberEventChanged != null)
			{
				MemberEventChanged(this, e);
			}
		}
		private Expression _value;
		private Event _memberEvent;

	}
}


