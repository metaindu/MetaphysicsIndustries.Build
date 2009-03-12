
/*****************************************************************************
 *                                                                           *
 *  Field.cs                                                                 *
 *  22 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class containing information about an automatically-created field.     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    public class Field : ProjectElement//, ISerializable
	{
		public Field()
		{
            _fieldType = SystemType.GetSystemType(typeof(object));
            Accessibility = MemberAccessibility.Private;
		}

        public override void Dispose()
        {
            ParentType = null;
            //FieldType = null;

            base.Dispose();
        }


        public override ProjectElement Clone()
        {
            Field dest = (Field)base.Clone();

            CloneField(dest, this);

            return dest;
        }

        protected static void CloneField(Field dest, Field source)
        {
            dest.Accessibility = source.Accessibility;
            dest.FieldType = source.FieldType;
            dest.IsInitOnly = source.IsInitOnly;
            dest.IsLiteral = source.IsLiteral;
            dest.IsStatic = source.IsStatic;
            dest.Name = source.Name;
        }



		public virtual bool IsStatic
		{
			get
			{
				return _isStatic;
			}
			set
			{
                if (IsStatic != value)
				{
                    _isStatic = value;
                    if (value)
					{
						IsLiteral = false;
					}
				}
			}
		}

        public override Project ParentProject
		{
			get
			{
                return ParentType != null ? ParentType.ParentProject : null;
			}
		}

		public virtual MemberAccessibility Accessibility
		{
			get
			{
				return _accessibility;
			}
			set
			{
                if (Accessibility != value)
				{
                    _accessibility = value;
				}
			}
		}

		public virtual Build.Type FieldType
		{
			get
			{
				return _fieldType;
			}
			set
			{
                if (_fieldType != value)
				{
                    _fieldType = value;
				}
			}
		}

		public virtual bool IsLiteral
		{
			get
			{
				return _isLiteral;
			}
			set
			{
                if (IsLiteral != value)
				{
                    _isLiteral = value;
                    if (value)
					{
						IsStatic = false;
						IsInitOnly = false;
					}
				}
			}
		}

		public virtual Type ParentType
		{
			get
			{
				return _parentType;
			}
			set
			{
                if (ParentType != value)
				{
					if (ParentType != null) { ParentType.Fields.Remove(this); }
                    _parentType = value;
					if (ParentType != null) { ParentType.Fields.Add(this); }
				}
			}
		}

		public virtual string Name
		{
			get
			{
				return _name;
			}
			set
			{
                if (Name != value)
				{
                    _name = value;
				}
			}
		}

		public virtual bool IsInitOnly
		{
			get
			{
				return _isInitOnly;
			}
			set
			{
                if (IsInitOnly != value)
				{
                    _isInitOnly = value;
                    if (value)
					{
						IsLiteral = false;
					}
				}
			}
		}

        private Expression _initialization;
        public Expression Initialization
        {
            get { return _initialization; }
            set { _initialization = value; }
        }


		private  bool                _isStatic;
        private MemberAccessibility _accessibility;
        private bool _isInitOnly;
        private string _name;
        private Build.Type _fieldType;
        private bool _isLiteral;
        private Type _parentType;
	}
}
