
/*****************************************************************************
 *                                                                           *
 *  MethodCallExpression.cs                                                  *
 *  12 April 2007                                                            *
 *  Date Generated: 7 February 2009                                          *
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



namespace MetaphysicsIndustries.Build
{
	public class MethodCallExpression : Expression, IExpressionContainer
	{
		public MethodCallExpression()
            :this(null,null)
		{
		}

		public MethodCallExpression(Expression initialValue, Method initialMemberMethod, params Expression[] initialArguments)
		{
			Value = initialValue;
			MemberMethod = initialMemberMethod;
            Arguments.AddRange(initialArguments);
		}

		public override void Dispose()
		{
			_arguments.Clear();

            base.Dispose();
		}

		public override ProjectElement Clone()
		{
			MethodCallExpression dest = (MethodCallExpression)base.Clone();
			CloneMethodCallExpression(dest, this);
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

        //keep Arg0 and Arg1 around until we can fix the code thath relies on them
		public virtual Expression Arg0
		{
			get
			{
                return Arguments.Count > 1 ? Arguments[0] : null;
			}

			set
			{
                if (Arg0 != value)
                {
                    if (Arg0 != null)
                    {
                        Arg0.ParentExpressionContainer = null;
                    } 
                    
                    if (value != null)
                    {
                        value.ParentExpressionContainer = this;
                    }

                    if (Arguments.Count < 1)
                    {
                        Arguments.Add(value);
                    }
                    else
                    {
                        Arguments[0] = value;
                    }
                }
			}
		}
		public virtual Expression Arg1
		{
			get
			{
                return Arguments.Count > 1 ? Arguments[1] : null;
			}

            set
            {
                if (Arg1 != value)
                {
                    if (Arg1 != null)
                    {
                        Arg1.ParentExpressionContainer = null;
                    }

                    if (value != null)
                    {
                        value.ParentExpressionContainer = this;
                    }

                    if (Arguments.Count < 1)
                    {
                        Arguments.Add(null);
                    }
                    if (Arguments.Count < 2)
                    {
                        Arguments.Add(value);
                    }
                    else
                    {
                        Arguments[1] = value;
                    }
                }
            }
		}

		public virtual event EventHandler ValueChanging;
		public virtual event EventHandler ValueChanged;
		public virtual event EventHandler MemberMethodChanging;
		public virtual event EventHandler MemberMethodChanged;

        protected static void CloneMethodCallExpression(MethodCallExpression dest, MethodCallExpression source)
        {
            if (source.Value != null)
            {
                dest.Value = (Expression)source.Value.Clone();
            }
            dest.MemberMethod = source.MemberMethod;
            if (source.Arg0 != null)
            {
                dest.Arg0 = (Expression)source.Arg0.Clone();
            }
            if (source.Arg1 != null)
            {
                dest.Arg1 = (Expression)source.Arg1.Clone();
            }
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
        //private Expression _arg0;
        //private Expression _arg1;


        #region IExpressionContainer Members

        //IList<Expression> IExpressionContainer.Expressions
        //{
        //    get { return Arguments; }
        //}

        #endregion
    }
}


