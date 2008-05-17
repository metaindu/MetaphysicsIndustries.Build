
/*****************************************************************************
 *                                                                           *
 *  PropertyAccessor.cs                                                      *
 *  24 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A special method that returns or sets the value of a property.           *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class PropertyAccessor : Method
	{
		public PropertyAccessor()
		{
        }

        public override void Dispose()
        {
            ParentProperty = null;

            base.Dispose();
        }

        //public override ProjectElement BeginClone()
        //{
        //    return new PropertyAccessor();
        //}

        
        public override ProjectElement Clone()
        {
            PropertyAccessor dest = (PropertyAccessor)base.Clone();

            ClonePropertyAccessor(dest, this);

            return dest;
        }

        protected static void ClonePropertyAccessor(PropertyAccessor dest, PropertyAccessor source)
        {
            //dest.AccessorType = source.AccessorType;
        }


        public override Type ParentType
		{
			get
			{
                if (ParentProperty == null)
                {
                    return null;
                }

				return ParentProperty.ParentType;
			}
			set
			{
				//throw new InvalidOperationException("Can't change the parent interface of an accessor" /*+ __WCODESIG__*/);
			}
		}

		public virtual Property ParentProperty
		{
			get
			{
				return _parentProperty;
			}
			set
			{
                if (_parentProperty != value)
				{
                    _parentProperty = value;
				}
			}
		}

		public virtual PropertyAccessorType AccessorType
		{
			get
			{
                if (ParentProperty == null)
                {
                    return PropertyAccessorType.Unknown;
                }

                if (ParentProperty.GetAccessor == this)
                {
                    return PropertyAccessorType.Get;
                }
                else if (ParentProperty.SetAccessor == this)
                {
                    return PropertyAccessorType.Set;
                }
                else
                {
                    return PropertyAccessorType.Unknown;
                }
			}
            //set
            //{
            //    if (_accessorType != value)
            //    {
            //        if (ParentProperty != null) { throw new InvalidOperationException("Can't change an accessor's type when it is attached to a property" /*+ __WCODESIG__*/); }
            //        _accessorType = value;
            //    }
            //}
		}

        public override Type ReturnType
		{
			get
			{
				if (AccessorType == PropertyAccessorType.Get)
				{
					return ParentProperty.PropertyType;
				}
				else
				{
					return base.ReturnType;
				}
			}
			set
			{
				//throw new InvalidOperationException("Can't set the return type of an accessor" /*+ __WCODESIG__*/);
			}
		}

        //public override string Container
        //{
        //    get
        //    {
        //        return ParentType.Name + "." + ParentProperty;
        //    }
        //}

        public override string Name
		{
			get
			{
				if (AccessorType == PropertyAccessorType.Get)
				{
					return "get";
				}
				else
				{
					return "set";
				}
			}
			set
			{
				//throw new InvalidOperationException("Can't set the name of an accessor" /*+ __WCODESIG__*/);
			}
		}

        protected Property _parentProperty;
        //protected PropertyAccessorType _accessorType;
	}
}
