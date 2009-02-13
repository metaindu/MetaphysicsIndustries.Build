
/*****************************************************************************
 *                                                                           *
 *  NewExpression.cs                                                         *
 *  12 April 2007                                                            *
 *  Date Generated: 10 January 2009                                          *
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



namespace MetaphysicsIndustries.Build
{
	public class NewExpression : Expression, IExpressionContainer
	{
		public NewExpression()
		{
		}

		public NewExpression(Type initialType, params Expression[] initialConstructorArguments)
		{
			Type = initialType;
            ConstructorArguments.Clear();
            ConstructorArguments.AddRange(initialConstructorArguments);
		}

		public override void Dispose()
		{

            base.Dispose();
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
        private List<Expression> _constructorArguments = new List<Expression>();
		public virtual List<Expression> ConstructorArguments
		{
			get
			{
                return _constructorArguments;
			}

            //set
            //{
            //    if (_constructorArgument != value)
            //    {
            //        if (ConstructorArgument != null) { ConstructorArgument.ParentExpressionContainer = null;
            //        } if (value != null) { value.ParentExpressionContainer = this;
            //        };
            //        _constructorArgument = value;
            //    }
            //}
		}

        //so we don't have to re-write NewExpressionInfoManager
        public Expression ConstructorArgument
        {
            get { return ConstructorArguments.Count > 0 ? ConstructorArguments[0] : null; }
            set
            {
                if (ConstructorArguments.Count > 0)
                {
                    ConstructorArguments[0] = value;
                }
                else
                {
                    ConstructorArguments.Add(value);
                }
            }
        }


        protected static void CloneNewExpression(NewExpression dest, NewExpression source)
        {
            dest.Type = source.Type;
            if (source.ConstructorArguments != null)
            {
                dest.ConstructorArguments.Clear();
                foreach (Expression arg in source.ConstructorArguments)
                {
                    dest.ConstructorArguments.Add((Expression)arg.Clone());
                }
            }
        }

		private Type _type;
        //private Expression _constructorArgument;


        #region IExpressionContainer Members

        //IList<Expression> IExpressionContainer.Expressions
        //{
        //    get { return ConstructorArguments; }
        //}

        #endregion
    }
}


