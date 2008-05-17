using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class EventInfoManager : InfoManager<Event>, INameContainer
    {
        public EventInfoManager()
            : base(new Event())
        {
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
