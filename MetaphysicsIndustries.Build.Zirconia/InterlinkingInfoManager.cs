using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class InterlinkingInfoManager : InfoManager<Interlinking>, INameContainer
    {
        public InterlinkingInfoManager()
            : base(new Interlinking())
        {
        }

        public override string Header
        {
            get { return "Interlinking: " + Name; }
        }

        #region INameContainer Members

        public string Name
        {
            get
            {
                return ProjectElement.Name;
            }
            set
            {
                ProjectElement.Name = value;
            }
        }

        #endregion
    }
}
