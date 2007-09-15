
/*****************************************************************************
 *                                                                           *
 *  Type.h                                                                   *
 *  27 January 2007                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries                                  *
 *                                                                           *
 *  A simple shell class that inherits from IType. Used mainly to allow      *
 *    UITypeEditor to function correctly. It is implemented as a shell       *
 *    instead of a replacement for IType to allow Interface to possibly      *
 *    inherit from some other class in the future.                           *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using System.Text;
using MetaphysicsIndustries.Build;
using System.ComponentModel;

namespace MetaphysicsIndustries.Build.Plugin
{
    //[DefaultPropertyAttribute("NameForDeclaration")]
    [EditorAttribute(typeof(MetaphysicsIndustries.Build.Plugin.TypeSelectionEditor),
    				 typeof(System.Drawing.Design.UITypeEditor))]
    [TypeConverterAttribute("MetaphysicsIndustries.Build.Plugin.TypeConverter")]
    public class Type// : IType
    {
        public Type(Build.Type _type)
        {
            //if (_type is MetaphysicsIndustries.Exercise0006.Type)
            //{
            //    throw new InvalidOperationException("Cannot nest one Type object within another");
            //}

            this.internaltype = _type;
        }

        //public Type(System.Type _type)
        //{
        //    this.internalsystemtype = _type;
        //}

        //public virtual ~Type(void)
        //{
        //}

        //public virtual string NameForDeclaration
        //{
        //    get
        //    {
        //        if (!this.IsProjectType)
        //        {
        //            string s;

        //            s = this.InternalSystemType.Name;
        //            if (this.InternalSystemType.IsClass ||
        //                this.InternalSystemType.IsInterface ||
        //                this.InternalSystemType.IsByRef)
        //            {
        //                s += "";
        //            }
        //            else if (this.InternalSystemType.IsPointer)
        //            {
        //                s += "*";
        //            }
        //            return s;
        //        }

        //        return this.InternalIType.NameForDeclaration;
        //    }
        //}
        //public virtual string NameForRvalue
        //{
        //    get
        //    {
        //        if (!this.IsProjectType)
        //        {
        //            return this.InternalSystemType.Name;
        //        }

        //        return this.InternalIType.NameForRvalue;
        //    }
        //}

        //public virtual bool IsProjectType
        //{
        //    get { return (this.InternalIType != null); }
        //}

	    public virtual Build.Type InternalType
	    {
		    get { return this.internaltype; }
	    }
        //public virtual System.Type InternalSystemType
        //{
        //    get { return this.internalsystemtype; }
        //}

	    protected Build.Type	internaltype;
        //protected System.Type	internalsystemtype;
        //[DisplayNameAttribute("This is the DisplayNameAttribute")]
        public virtual string NameForDeclaration
        {
            get
            {
                return this.InternalType.Name;
            }
        }

    }
}
