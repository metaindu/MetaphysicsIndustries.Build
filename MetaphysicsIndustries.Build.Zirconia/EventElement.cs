using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class EventElement : ZirconiaElement<Event>, INameContainer
    {
        public EventElement()
            : this(new Event(), new EventInfoManager(new Event()))
        {
        }

        public EventElement(Event projectElement, InfoManager<Event> infoManager)
            : base(projectElement, infoManager)
        {
            //raise accessor?
        }

        public override string Header
        {
            get { return "Event: " + ProjectElement.Name; }
        }

        public string Name
        {
            get { return ProjectElement.Name; }
            set { ProjectElement.Name = value; }
        }
    }
}
