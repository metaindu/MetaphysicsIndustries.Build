using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class EventMenuItemSource : SingleMenuItemSource<Event, Event, EventInfoManager>
    {
        public EventMenuItemSource()
            : base("Event")
        {
        }
    }
}
