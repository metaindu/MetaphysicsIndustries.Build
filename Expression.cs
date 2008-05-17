
/*****************************************************************************
 *                                                                           *
 *  Expression.cs                                                            *
 *  11 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 16 August 2007                               *
 *                                                                           *
 *  An abstract class that serves as the base class for all expression       *
 *    classes. Expressions are the smallest building blocks of               *
 *    functionality in a high-level programming language.                    *
 *                                                                           *
 *****************************************************************************/



using System;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
    public abstract class Expression : ProjectElement//, ISerializable
	{
		public Expression()
		{
		}

        //public override void Dispose()
        //{
        //    base.Dispose();
        //}

        //public virtual void Serialize(SerializationContext ser)
        //{
        //    InternalSerialize(ser);
        //}

        //public virtual void Deserialize(DeserializationContext des)
        //{
        //    InternalDeserialize(des);
        //}

        public Statement ParentStatement
        {
            get
            {
                IExpressionContainer ec = ParentExpressionContainer;

                if (ec == null)
                {
                    return null;
                }

                while (ec is Expression)
                {
                    if ((ec as Expression).ParentExpressionContainer == ec)
                    {
                        return null;
                    }
                    ec = (ec as Expression).ParentExpressionContainer;
                    if (ec == null)
                    {
                        return null;
                    }
                }

                if (ec is Statement)
                {
                    return ec as Statement;
                }

                return null;
            }
        }

        public IExpressionContainer ParentExpressionContainer
        {
            get
            {
                return _parentExpressionContainer;
            }
            set
            {
                _parentExpressionContainer = value;
            }
        }

        //protected abstract void InternalSerialize(SerializationContext ser);
        //protected abstract void InternalDeserialize(DeserializationContext des);

        private IExpressionContainer _parentExpressionContainer = null;

        #region IElementOfProject Members

        public override Project ParentProject
        {
            get
            {
                return ParentStatement != null ? ParentStatement.ParentProject : null;
            }
        }

        #endregion
    }
}

