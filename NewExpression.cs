
/*****************************************************************************
 *                                                                           *
 *  NewExpression.cs                                                         *
 *  12 April 2007                                                            *
 *  Date Generated: 8 January 2008                                           *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "new expression expression".                   *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
	public class NewExpression : Expression, IExpressionContainer
	{
		public NewExpression()
		{
		}

		public NewExpression(Type initialType, Expression initialConstructorArgument)
		{
			_type = initialType;
			_constructorArgument = initialConstructorArgument;
		}

		public override void Dispose()
		{
		}

		public override ProjectElement Clone()
		{
			NewExpression dest = (NewExpression)base.Clone();
			CloneNewExpression(dest, this);
			return dest;
		}

		public virtual Type Type
		{
			get
			{
				return _type;
			}

			set
			{
				if (_type != value)
				{
					_type = value;
				}
			}
		}
		public virtual Expression ConstructorArgument
		{
			get
			{
				return _constructorArgument;
			}

			set
			{
				if (_constructorArgument != value)
				{
					if (ConstructorArgument != null) { ConstructorArgument.ParentExpressionContainer = null;
					} if (value != null) { value.ParentExpressionContainer = this;
					};
					_constructorArgument = value;
				}
			}
		}

		protected override void InternalSerialize(SerializationContext ser)
		{
			ser.WriteLine(ser.GetIdFromObject(Type).ToString());
			ser.WriteLine(ser.GetIdFromObject(ConstructorArgument).ToString());
		}

		protected override void InternalDeserialize(DeserializationContext des)
		{
			StringEnumerator lines = des.GetLines();
			Type = (Type)des.GetObjectFromId(int.Parse(lines.GetNext()));
			ConstructorArgument = (Expression)des.GetObjectFromId(int.Parse(lines.GetNext()));
		}

		protected static void CloneNewExpression(NewExpression dest, NewExpression source)
		{
			dest.Type = source.Type;
			if (source.ConstructorArgument != null){;
			dest.ConstructorArgument = (Expression)source.ConstructorArgument.Clone();
			};
		}

		private Type _type;
		private Expression _constructorArgument;

	}
}


