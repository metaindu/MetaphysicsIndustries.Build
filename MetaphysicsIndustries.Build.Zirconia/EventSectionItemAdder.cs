using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class EventSectionItemAdder : SectionItemAdder<Event, EventElement>
    {
        public EventSectionItemAdder(ICollectionValueManager<Event> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Event"; }
        }
    }
}
