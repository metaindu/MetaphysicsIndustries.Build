using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class EventAccessorInfoManager : MethodInfoManagerBase<EventAccessor>
    {
        public EventAccessorInfoManager()
            : base(new EventAccessor())
        {
        }

        protected override string InternalHeader
        {
            get { return "Event Accessor"; }
        }
    }
}
