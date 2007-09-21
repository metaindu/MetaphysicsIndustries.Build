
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
    public class Field : ProjectElement, ISerializable
	{
		public Field()
		{
            _fieldType = SystemType.GetSystemType(typeof(object));
		}

        //public  void Dispose()
        //{
        //}

		public virtual void Serialize(SerializationContext tw)
		{
			tw.WriteLine(Name);
			tw.WriteLine(Accessibility.ToString());
			tw.WriteLine(tw.GetIdFromObject(FieldType).ToString());
			tw.WriteLine(IsLiteral.ToString());
			tw.WriteLine(IsInitOnly.ToString());
			tw.WriteLine(IsStatic.ToString());
		}

        //public virtual string CalcFieldDeclaration()
        //{
        //    return FieldType.Name + "\t" + Name + ";";
        //}

		public virtual void Deserialize(DeserializationContext tr)
		{
			StringEnumerator	lines = tr.GetLines();
			Name = lines.GetNext();
			Accessibility = (MemberAccessibility)Enum.Parse(typeof(MemberAccessibility), lines.GetNext());
			FieldType = (Build.Type)tr.GetObjectFromId(int.Parse(lines.GetNext()));
			IsLiteral = bool.Parse(lines.GetNext());
			IsInitOnly = bool.Parse(lines.GetNext());
			IsStatic = bool.Parse(lines.GetNext());
		}

		public virtual bool IsStatic
		{
			get
			{
				return isstatic;
			}
			set
			{
                if (IsStatic != value)
				{
                    isstatic = value;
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
				return ParentType.ParentProject;
			}
		}

		public virtual MemberAccessibility Accessibility
		{
			get
			{
				return accessibility;
			}
			set
			{
                if (Accessibility != value)
				{
                    accessibility = value;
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
                if (FieldType != value)
				{
                    _fieldType = value;
				}
			}
		}

		public virtual bool IsLiteral
		{
			get
			{
				return isliteral;
			}
			set
			{
                if (IsLiteral != value)
				{
                    isliteral = value;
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
				return name;
			}
			set
			{
                if (Name != value)
				{
                    name = value;
				}
			}
		}

		public virtual bool IsInitOnly
		{
			get
			{
				return isinitonly;
			}
			set
			{
                if (IsInitOnly != value)
				{
                    isinitonly = value;
                    if (value)
					{
						IsLiteral = false;
					}
				}
			}
		}

		protected  bool                isstatic;
		protected  MemberAccessibility accessibility;
		protected  bool                isinitonly;
		protected  string              name;
		protected  Build.Type          _fieldType;
		protected  bool                isliteral;
		protected  Type               _parentType;
	}
}
