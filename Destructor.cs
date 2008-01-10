
/*****************************************************************************
 *                                                                           *
 *  Destructor.cs                                                            *
 *  24 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class's destructor method.                                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    public class Destructor : Method
    {
        public Destructor()
        {

        }

        public override Type ParentType
        {
            get
            {
                return ParentClass;
            }
            set
            {
                ParentClass = (value as Class);
            }
        }

        public override Type ReturnType
        {
            get
            {
                return null;
            }
            set
            {
                //throw new InvalidOperationException("Cannot specify the return type of a destructor" /*+ __WCODESIG__*/);
            }
        }

        public virtual Class ParentClass
        {
            get
            {
                return _parentClass;
            }
            set
            {
                if (_parentClass != value)
                {
                    if (_parentClass != null)
                    {
                        _parentClass.Destructor = null;
                    }
                    _parentClass = value;
                    if (_parentClass != null)
                    {
                        _parentClass.Destructor = this;
                    }
                }
            }
        }

        public override string Name
        {
            get
            {
                return "~" + ParentClass.Name;
            }
            set
            {
                //throw new InvalidOperationException("Cannot specify the name of a destructor" /*+ __WCODESIG__*/);
            }
        }

        public override MemberAccessibility Accessibility
        {
            get
            {
                return MemberAccessibility.Public;
            }
            set
            {
                //throw new InvalidOperationException("Cannot specify the accessibility of a destructor" /*+ __WCODESIG__*/);
            }
        }

        private Class _parentClass;
    }
}
