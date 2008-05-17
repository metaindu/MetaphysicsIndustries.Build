
/*****************************************************************************
 *                                                                           *
 *  EventAccessor.cs                                                         *
 *  24 October 2006                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2006 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A special method that adds to or removes from an event's delegate        *
 *    list, or invokes the event.                                            *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class EventAccessor : Method
	{
		public EventAccessor()
		{
		}

        public override void Dispose()
        {
            ParentEvent = null;

            base.Dispose();
        }

        //public override ProjectElement BeginClone()
        //{
        //    return new EventAccessor();
        //}
        public override ProjectElement Clone()
        {
            EventAccessor dest = (EventAccessor)base.Clone();

            CloneEventAccessor(dest, this);

            return dest;
        }
        protected static void CloneEventAccessor(EventAccessor dest, EventAccessor source)
        {
            //dest.AccessorType = source.AccessorType;
        }

        public override Type ParentType
		{
			get
			{
				return ParentEvent.ParentType;
			}
			set
			{
				//throw new InvalidOperationException("Can't change the parent interface of an accessor" /*+ __WCODESIG__*/);
			}
		}

		public virtual EventAccessorType AccessorType
		{
			get
			{
                //return _accessorType;
                if (ParentEvent == null)
                {
                    return EventAccessorType.Unknown;
                }

                if (ParentEvent.AddAccessor == this)
                {
                    return EventAccessorType.Add;
                }
                else if (ParentEvent.RemoveAccessor == this)
                {
                    return EventAccessorType.Remove;
                }
                else if (ParentEvent.RaiseAccessor == this)
                {
                    return EventAccessorType.Raise;
                }
                else
                {
                    return EventAccessorType.Unknown;
                }
			}
            //set
            //{
            //    if (AccessorType != value)
            //    {
            //        if (ParentEvent != null) { throw new InvalidOperationException("Cannot change an accessor's type while it is attached to an event" /*+ __WCODESIG__*/); }
            //        _accessorType = value;
            //    }
            //}
		}

		public virtual Event ParentEvent
		{
			get
			{
				return _parentEvent;
			}
			set
			{
                if (ParentEvent != value)
				{
					Event	e2;
					
					e2 = ParentEvent;
                    _parentEvent = value;
					if (e2 != null)
					{
						if (AccessorType == EventAccessorType.Add)
						{
							if (e2.AddAccessor == this)
							{
								e2.AddAccessor = null;
							}
						}
						else if (AccessorType == EventAccessorType.Remove)
						{
							if (e2.RemoveAccessor == this)
							{
								e2.RemoveAccessor = null;
							}
						}
						else if (AccessorType == EventAccessorType.Raise)
						{
							if (e2.RaiseAccessor == this)
							{
								e2.RaiseAccessor = null;
							}
						}
					}
				}
			}
		}

        public override Type ReturnType
		{
			set
			{
				//throw new InvalidOperationException("Cannot set the return type of an accessor" /*+ __WCODESIG__*/);
			}
		}

        //public override string Container
        //{
        //    get
        //    {
        //        return ParentType.Name + "." + ParentEvent.Name;
        //    }
        //}

        public override string Name
		{
			get
			{
				if (AccessorType == EventAccessorType.Add)
				{
                    return "add";
				}
				else if (AccessorType == EventAccessorType.Remove)
				{
                    return "remove";
				}
				else if (AccessorType == EventAccessorType.Raise)
				{
                    return "raise";
				}

                throw new InvalidOperationException("Event accessor does not have a valid accessor type" /*+ __WCODESIG__*/);
			}
			set
			{
				//throw new InvalidOperationException("Cannot set the name of an accessor" /*+ __WCODESIG__*/);
			}
		}

        private Event _parentEvent;
        //private EventAccessorType _accessorType;
	}
}
