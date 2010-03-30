
/*****************************************************************************
 *                                                                           *
 *  Property.cs                                                              *
 *  22 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class containing information about an automatically-created property.  *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using System.Text;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    public class Property : ProjectElement//, ISerializable
	{
		public Property()
		{
		}

        public Property(Type type, string name)
        {
            _propertyType = type;
            _name = name;
        }

        public override void Dispose()
        {
            GetAccessor = null;
            SetAccessor = null;
            ParentType = null;
            //PropertyType = null;
        }


        public override ProjectElement Clone()
        {
            Property dest = (Property)base.Clone();

            CloneProperty(dest, this);

            return dest;
        }

        protected static void CloneProperty(Property dest, Property source)
        {
            dest.Accessibility = source.Accessibility;
            if (source.GetAccessor != null)
            {
                dest.GetAccessor = (PropertyAccessor)source.GetAccessor.Clone();
            }
            dest.IsStatic = source.IsStatic;
            dest.IsVirtual = source.IsVirtual;
            dest.Name = source.Name;
            dest.PropertyType = source.PropertyType;
            if (source.SetAccessor != null)
            {
                dest.SetAccessor = (PropertyAccessor)source.SetAccessor.Clone();
            }
        }

        //public virtual string[] CalcBody()
        //{
        //    List<string>			lines;
        //    string[]			r;
			
        //    StringBuilder	sb;
        //    sb = new StringBuilder();
        //    lines = new List<string>();
        //    if (GetAccessor != null)
        //    {
        //        r = GetAccessor.CalcBody();
        //        lines.AddRange(Array.AsReadOnly(r));
        //        if (SetAccessor != null)
        //        {
        //            lines.Add(string.Empty);
        //        }
        //    }
        //    if (SetAccessor != null)
        //    {
        //        r = SetAccessor.CalcBody();
        //        lines.AddRange(Array.AsReadOnly(r));
        //    }
        //    return lines.ToArray();
        //}

        //public virtual void Serialize(SerializationContext tw)
        //{
        //    tw.WriteLine(Name);
        //    tw.WriteLine(Accessibility.ToString());
        //    tw.WriteLine(tw.GetIdFromObject(PropertyType).ToString());
        //    if (GetAccessor != null)
        //    {
        //        tw.WriteLine(true.ToString());
        //        tw.WriteLineId(GetAccessor);
        //    }
        //    else
        //    {
        //        tw.WriteLine(false.ToString());
        //    }
        //    if (SetAccessor != null)
        //    {
        //        tw.WriteLine(true.ToString());
        //        tw.WriteLineId(SetAccessor);
        //    }
        //    else
        //    {
        //        tw.WriteLine(false.ToString());
        //    }
        //    tw.WriteLine(IsVirtual.ToString());
        //    tw.WriteLine(IsStatic.ToString());
        //}

        //public virtual void Deserialize(DeserializationContext tr)
        //{
        //    StringEnumerator	lines = tr.GetLines();
        //    Name = lines.GetNext();
        //    Accessibility = (MemberAccessibility)Enum.Parse(typeof(MemberAccessibility), lines.GetNext());
        //    PropertyType = (Build.Type)tr.GetObjectFromId(int.Parse(lines.GetNext()));
        //    bool hasAccessor = bool.Parse(lines.GetNext());
        //    if (hasAccessor)
        //    {
				
				
				
				
				
        //        GetAccessor = (PropertyAccessor)tr.GetObjectFromId(int.Parse(lines.GetNext()));
        //    }
        //    else
        //    {
        //        if (GetAccessor != null)
        //        {
        //            PropertyAccessor	pa;
        //            pa = GetAccessor;
        //            GetAccessor = null;
        //            pa.Dispose();
        //        }
        //    }
			
        //    hasAccessor = bool.Parse(lines.GetNext());
        //    if (hasAccessor)
        //    {
				
				
				
				
				
        //        SetAccessor = (PropertyAccessor)tr.GetObjectFromId(int.Parse(lines.GetNext()));
        //    }
        //    else
        //    {
        //        if (SetAccessor != null)
        //        {
        //            PropertyAccessor	pa;
        //            pa = SetAccessor;
        //            SetAccessor = null;
        //            pa.Dispose();
        //        }
        //    }
        //    IsVirtual = bool.Parse(lines.GetNext());
        //    IsStatic = bool.Parse(lines.GetNext());
        //}

        //public virtual string[] CalcPropertyDeclaration()
        //{
        //    StringBuilder	sb;
        //    List<string>			lines;
        //    sb = new StringBuilder();
        //    lines = new List<string>(5);
        //    if (IsVirtual)
        //    {
        //        sb.Append("virtual ");
        //    }
        //    else if (IsStatic)
        //    {
        //        sb.Append("static ");
        //    }
        //    sb.Append("property ");
        //    sb.Append(PropertyType.Name);
        //    sb.Append(" ");
        //    sb.Append(Name);
        //    if (GetAccessor == null && SetAccessor == null)
        //    {
        //        sb.Append(";");
        //    }
        //    lines.Add(sb.ToString());
        //    if (GetAccessor != null || SetAccessor != null)
        //    {
        //        lines.Add("{");
        //        if (GetAccessor != null)
        //        {
        //            sb.Length = 0;
        //            sb.Append("\t");
        //            sb.Append(GetAccessor.CalcMethodDeclaration());
        //            lines.Add(sb.ToString());
        //        }
        //        if (SetAccessor != null)
        //        {
        //            sb.Length = 0;
        //            sb.Append("\t");
        //            sb.Append(SetAccessor.CalcMethodDeclaration());
        //            lines.Add(sb.ToString());
        //        }
        //        lines.Add("}");
        //    }
        //    return lines.ToArray();
        //}

		public virtual PropertyAccessor SetAccessor
		{
			get
			{
				return _setAccessor;
			}
			set
			{
                if (_setAccessor != value)
				{
                    _setAccessor = value;
                    if (value != null)
					{
                        value.ParentProperty = null;
                        //value.AccessorType = PropertyAccessorType.Set;
                        value.ParentProperty = this;
					}
				}
			}
		}

		public virtual bool IsStatic
		{
			get
			{
				return _isStatic;
			}
			set
			{
                if (_isStatic != value)
				{
                    _isStatic = value;
                    if (value) { IsVirtual = false; }
				}
			}
		}

		public virtual bool IsVirtual
		{
			get
			{
				return _isVirtual;
			}
			set
			{
                if (_isVirtual != value)
				{
                    _isVirtual = value;
                    if (value) { IsStatic = false; }
				}
			}
		}

		public virtual PropertyAccessor GetAccessor
		{
			get
			{
				return _getAccessor;
			}
			set
			{
                if (_getAccessor != value)
				{
                    _getAccessor = value;
                    if (value != null)
					{
                        value.ParentProperty = null;
                        //value.AccessorType = PropertyAccessorType.Get;
                        value.ParentProperty = this;
					}
				}
			}
		}

        public override Project ParentProject
		{
			get
			{
                if (ParentType == null)
                {
                    return null;
                }

				return ParentType.ParentProject;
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
                if (_accessibility != value)
				{
                    _accessibility = value;
				}
			}
		}

		public virtual Build.Type PropertyType
		{
			get
			{
				return _propertyType;
			}
			set
			{
                //if (value == null) { throw new ArgumentNullException("t" /*+ __WCODESIG__*/); }
                if (_propertyType != value)
				{
                    _propertyType = value;
					UpdateSetAccessorParameters();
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
                if (_parentType != value)
				{
					if (_parentType != null)
					{
						_parentType.Properties.Remove(this);
					}
                    _parentType = value;
					if (_parentType != null)
					{
						_parentType.Properties.Add(this);
					}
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
                if (_name != value)
				{
                    _name = value;
				}
			}
		}

		protected virtual void UpdateSetAccessorParameters()
		{
			if (SetAccessor != null)
			{
				SetAccessor.Parameters.Clear();
				SetAccessor.Parameters.Add(new Parameter(PropertyType, "value"));
			}
		}

        private string _name;
        private Build.Type _propertyType = SystemTypes.Object;
        private Type _parentType;
        private PropertyAccessor _getAccessor;
        private PropertyAccessor _setAccessor;
        private MemberAccessibility _accessibility;
        private bool _isStatic;
        private bool _isVirtual;
	}
}
