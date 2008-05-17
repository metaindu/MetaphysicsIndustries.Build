using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class EventElementSection : ElementSection<Event>
        //where TParent : Build.Type//, new()
    {
        public EventElementSection(ICollectionValueManager<Event> valueManager)
            : base(valueManager, new EventMenuItemSource())
        {
        }
        
        static EventElementSection()
        {
            //SingleItemAdderStatic = new EventSectionItemAdder();
        }

        public override string ContentClassName
        {
            get { return "Event"; }
        }

        //public override ItemAdderBase[] GetMenuItems()
        //{
        //    List<ItemAdderBase> list = new List<ItemAdderBase>(base.GetMenuItems());
        //    list.Add(new EventSectionItemAdder(ValueManager));
        //    return list.ToArray();
        //}
    }
}
