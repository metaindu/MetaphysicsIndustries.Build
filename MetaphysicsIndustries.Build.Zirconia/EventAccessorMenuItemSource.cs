using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class EventAccessorMenuItemSource : SingleMenuItemSource<EventAccessor, EventAccessor, EventAccessorInfoManager>
    {
        public EventAccessorMenuItemSource()
            : base("Event Accessor")
        {
        }
    }
}
