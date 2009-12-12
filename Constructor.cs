
/*****************************************************************************
 *                                                                           *
 *  Constructor.cs                                                           *
 *  24 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A specialized method for constructors.                                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    public class Constructor : Method
    {
        public Constructor()
        {

        }

        //public override ProjectElement BeginClone()
        //{
        //    return new Constructor();
        //}

        public override Type ReturnType
        {
            get
            {
                return null; //void?
            }
            set
            {
                //throw new InvalidOperationException("Cannot specify the return type of a constructor" /*+ __WCODESIG__*/);
            }
        }

        public override Type ParentType
        {
            //get
            //{
            //    return _parentType;
            //}
            set
            {
                if (base.ParentType != value)
                {
                    if (ParentType != null)
                    {
                        ParentType.Constructors.Remove(this);
                    }

                    //base.ParentType = value;
                    SetParentType(value);

                    if (ParentType != null)
                    {
                        ParentType.Constructors.Add(this);
                    }
                }
            }
        }

        public override string Name
        {
            get
            {
                if (ParentType == null)
                {
                    return string.Empty;
                }

                return ParentType.Name;
            }
            set
            {
                //throw new InvalidOperationException("Cannot specify the name of a constructor" /*+ __WCODESIG__*/);
            }
        }

        //private Type _parentType;

        public override bool IsStatic
        {
            get { return false; }
            set { }
        }

        public override bool IsAbstract
        {
            get { return false; }
            set { }
        }

    }
}
