
/*****************************************************************************
 *                                                                           *
 *  Event.cs                                                                 *
 *  22 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A class containing information about an automatically-created event.     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using System.Diagnostics;
using MetaphysicsIndustries.Serialization;

namespace MetaphysicsIndustries.Build
{
    public class Event : ProjectElement//, ISerializable
	{
		public Event()
		{
			_eventType = SystemType.GetSystemType(typeof(System.EventHandler));
		}

        public override void Dispose()
        {
            AddAccessor = null;
            RemoveAccessor = null;
            //EventType = null;
            ParentType = null;
            RaiseAccessor = null;

            base.Dispose();
        }

        
        public override ProjectElement Clone()
        {
            Event dest = (Event)base.Clone();

            CloneEvent(dest, this);

            return dest;
        }

        protected static void CloneEvent(Event dest, Event source)
        {
            dest.Accessibility = source.Accessibility;
            if (source.AddAccessor != null)
            {
                dest.AddAccessor = (EventAccessor)source.AddAccessor.Clone();
            }
            dest.EventType = source.EventType;
            dest.IsStatic = source.IsStatic;
            dest.IsVirtual = source.IsVirtual;
            dest.Name = source.Name;
            if (source.RaiseAccessor != null)
            {
                dest.RaiseAccessor = (EventAccessor)source.RaiseAccessor.Clone();
            }
            if (source.RemoveAccessor != null)
            {
                dest.RemoveAccessor = (EventAccessor)source.RemoveAccessor.Clone();
            }
        }


        //public virtual void Serialize(SerializationContext tw)
        //{
        //    tw.WriteLine(Name);
        //    tw.WriteLine(Accessibility.ToString());
        //    Debug.WriteLine("Event.Type" /*+ __WCODESIG__*/);
        //    if (AddAccessor != null)
        //    {
        //        tw.WriteLine(true.ToString());
        //        tw.WriteLineId(AddAccessor);
        //    }
        //    else
        //    {
        //        tw.WriteLine(false.ToString());
        //    }
        //    if (RemoveAccessor != null)
        //    {
        //        tw.WriteLine(true.ToString());
        //        tw.WriteLineId(RemoveAccessor);
        //    }
        //    else
        //    {
        //        tw.WriteLine(false.ToString());
        //    }
        //    if (RaiseAccessor != null)
        //    {
        //        tw.WriteLine(true.ToString());
        //        tw.WriteLineId(RaiseAccessor);
        //    }
        //    else
        //    {
        //        tw.WriteLine(false.ToString());
        //    }
        //    tw.WriteLine(IsVirtual.ToString());
        //    tw.WriteLine(IsStatic.ToString());
        //}

        //public virtual string[] CalcBody()
        //{
        //    List<string>	lines;
        //    lines = new List<string>();
        //    if (AddAccessor != null)
        //    {
        //        lines.AddRange(Array.AsReadOnly(AddAccessor.CalcBody()));
        //        if (RemoveAccessor != null || RaiseAccessor != null)
        //        {
        //            lines.Add("\n");
        //        }
        //    }
        //    if (RemoveAccessor != null)
        //    {
        //        lines.AddRange(Array.AsReadOnly(RemoveAccessor.CalcBody()));
        //        if (RaiseAccessor != null)
        //        {
        //            lines.Add("\n");
        //        }
        //    }
        //    if (RaiseAccessor != null)
        //    {
        //        lines.AddRange(Array.AsReadOnly(RaiseAccessor.CalcBody()));
        //    }
        //    return lines.ToArray();
        //}

        //public virtual void Deserialize(DeserializationContext tr)
        //{
        //    StringEnumerator	lines = tr.GetLines();
        //    Name = lines.GetNext();
        //    Accessibility = (MemberAccessibility)Enum.Parse(typeof(MemberAccessibility), lines.GetNext());
        //    Debug.WriteLine("Event.Type" /*+ __WCODESIG__*/);
        //    bool	hasAccessor;
        //    hasAccessor = bool.Parse(lines.GetNext());
        //    if (hasAccessor)
        //    {
        //        AddAccessor = (EventAccessor)tr.GetObjectFromId(int.Parse(lines.GetNext()));
        //    }
        //    else
        //    {
        //        AddAccessor = null;
        //    }
        //    hasAccessor = bool.Parse(lines.GetNext());
        //    if (hasAccessor)
        //    {
        //        RemoveAccessor = (EventAccessor)tr.GetObjectFromId(int.Parse(lines.GetNext()));
        //    }
        //    else
        //    {
        //        RemoveAccessor = null;
        //    }
        //    hasAccessor = bool.Parse(lines.GetNext());
        //    if (hasAccessor)
        //    {
        //        RaiseAccessor = (EventAccessor)tr.GetObjectFromId(int.Parse(lines.GetNext()));
        //    }
        //    else
        //    {
        //        RaiseAccessor = null;
        //    }
        //    IsVirtual = bool.Parse(lines.GetNext());
        //    IsStatic = bool.Parse(lines.GetNext());
        //}

        //public virtual string[] CalcEventDeclaration()
        //{
        //    System.Text.StringBuilder	sb;
        //    List<string>					lines;
        //    sb = new System.Text.StringBuilder();
        //    lines = new List<string>();
        //    if (IsVirtual)
        //    {
        //        sb.Append("virtual ");
        //    }
        //    else if (IsStatic)
        //    {
        //        sb.Append("static ");
        //    }
        //    sb.Append("event ");
        //    sb.Append(EventType.Name);
        //    sb.Append(" ");
        //    sb.Append(Name);
        //    if (AddAccessor == null && RemoveAccessor == null && RaiseAccessor == null)
        //    {
        //        sb.Append(";");
        //    }
        //    lines.Add(sb.ToString());
        //    if (AddAccessor != null || RemoveAccessor != null || RaiseAccessor != null)
        //    {
        //        lines.Add("{");
        //        if (AddAccessor != null)
        //        {
        //            sb.Length = 0;
        //            sb.Append("\t");
        //            sb.Append(AddAccessor.CalcMethodDeclaration());
        //            lines.Add(sb.ToString());
        //        }
        //        if (RemoveAccessor != null)
        //        {
        //            sb.Length = 0;
        //            sb.Append("\t");
        //            sb.Append(RemoveAccessor.CalcMethodDeclaration());
        //            lines.Add(sb.ToString());
        //        }
        //        if (RaiseAccessor != null)
        //        {
        //            sb.Length = 0;
        //            sb.Append("\t");
        //            sb.Append(RaiseAccessor.CalcMethodDeclaration());
        //            lines.Add(sb.ToString());
        //        }
        //        lines.Add("}");
        //    }
        //    return lines.ToArray();
        //}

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
						IsVirtual = false;
					}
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
                if (IsVirtual != value)
				{
                    _isVirtual = value;
                    if (value)
					{
						IsStatic = false;
					}
				}
			}
		}

		public virtual EventAccessor RaiseAccessor
		{
			get
			{
				return _raiseAccessor;
			}
			set
			{
                if (RaiseAccessor != value)
				{
                    _raiseAccessor = value;
                    if (value != null)
					{
                        value.ParentEvent = null;
                        //value.AccessorType = EventAccessorType.Raise;
                        value.ParentEvent = this;
					}
				}
			}
		}

		public virtual EventAccessor AddAccessor
		{
			get
			{
				return _addAccessor;
			}
			set
			{
                if (_addAccessor != value)
				{
                    _addAccessor = value;
                    if (value != null)
					{
                        value.ParentEvent = null;
                        //value.AccessorType = EventAccessorType.Add;
                        value.ParentEvent = this;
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
                if (_accessibility != value)
				{
                    _accessibility = value;
				}
			}
		}

		public virtual Build.Type EventType
		{
			get
			{
				return _eventType;
			}
			set
			{
                if (_eventType != value)
				{
                    _eventType = value;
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
					if (ParentType != null) { ParentType.Events.Remove(this); }
                    _parentType = value;
					if (ParentType != null) { ParentType.Events.Add(this); }
				}
			}
		}

		public virtual EventAccessor RemoveAccessor
		{
			get
			{
				return _removeAccessor;
			}
			set
			{
                if (RemoveAccessor != value)
				{
                    _removeAccessor = value;
                    if (value != null)
					{
                        value.ParentEvent = null;
                        //value.AccessorType = EventAccessorType.Remove;
                        value.ParentEvent = this;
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

        private bool _isStatic;
        private MemberAccessibility _accessibility;
        private Type _parentType;
        private EventAccessor _raiseAccessor;
        private bool _isVirtual;
        private string _name;
        private EventAccessor _removeAccessor;
        private EventAccessor _addAccessor;
        private Build.Type _eventType;
	}
}
