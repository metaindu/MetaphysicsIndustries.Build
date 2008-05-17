
/*****************************************************************************
 *                                                                           *
 *  Statement.cs                                                             *
 *  18 September 2007                                                        *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{
    public abstract partial class Statement : ProjectElement, IDisposable//, ISerializable
    {
        public override void Dispose()
        {
            ParentStatementContainer = null;
            //ParentStatementContainerBase = null;

            base.Dispose();
        }

        public Method ParentMethod
        {
            get
            {
                if (ParentStatementContainer == null)
                {
                    return null;
                }

                if (ParentStatementContainer is Method)
                {
                    return (Method)ParentStatementContainer;
                }

                if (ParentStatementContainer is Statement)
                {
                    return ((Statement)ParentStatementContainer).ParentMethod;
                }

                if (ParentStatementContainer is IfStatement.ElseBlock)
                {
                    return ((IfStatement.ElseBlock)ParentStatementContainer).Parent.ParentMethod;
                }

                throw new InvalidOperationException("unkown statement container");

                //IStatementContainerBase sc;

                //if (ParentStatementContainer != null)
                //{
                //    sc = ParentStatementContainer;
                //}
                //else
                //{
                //    sc = ParentStatementContainerBase;
                //}

                //if (sc == null)
                //{
                //    return null;
                //}

                //while (sc is Statement)
                //{
                //    Statement st = sc as Statement;

                //    if (st.ParentStatementContainer != null)
                //    {
                //        sc = (sc as Statement).ParentStatementContainer;
                //    }
                //    else
                //    {
                //        sc = st.ParentStatementContainerBase;
                //    }

                //    if (sc == null)
                //    {
                //        return null;
                //    }
                //}

                //if (sc is Method)
                //{
                //    return sc as Method;
                //}

                //return null;
            }
        }

        #region IElementOfProject Members

        public override Project ParentProject
        {
            get 
            {
                return ParentMethod != null ? ParentMethod.ParentProject : null;
            }
        }

        #endregion
    }
}
