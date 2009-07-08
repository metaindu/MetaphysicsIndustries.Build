using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build
{
    public class SystemNamespace : Namespace
    {
        protected SystemNamespace(string name)
            : base()
        {
            base.Name = name;
        }

        private static Dictionary<string, SystemNamespace> _systemNamespaces = new Dictionary<string, SystemNamespace>();

        public static SystemNamespace GetSystemNamespace(string name)
        {
            if (_systemNamespaces.ContainsKey(name))
            {
                return _systemNamespaces[name];
            }

            SystemNamespace sns = new SystemNamespace(name);

            _systemNamespaces.Add(name, sns);

            return sns;
        }

        public override string Name
        {
            get { return base.Name; }
            set { }
        }

        public override Namespace ParentNamespace
        {
            get { return base.ParentNamespace; }
            set { }
        }
    }
}
