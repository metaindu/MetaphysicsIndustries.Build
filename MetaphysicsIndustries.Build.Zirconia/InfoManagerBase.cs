using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class InfoManagerBase : IDisposable
    {
        protected static Dictionary<System.Type, InfoManagerBase> _defaultInfoManagers = new Dictionary<System.Type, InfoManagerBase>();

        public virtual void Dispose()
        {
        }

        //public virtual MenuItem[] GetMenuItems()
        //{
        //    return new MenuItem[0];
        //}

        //public abstract string ContentClassName { get; }

        public abstract ProjectElement ProjectElementBase { get; }

        public abstract string Header { get; }

        public virtual string ElementName
        {
            get { return "ProjectElement"; }
        }
    }
}
