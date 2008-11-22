using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;

namespace MetaphysicsIndustries.Build
{
    public class Extractor
    {
        public Project Extract(Assembly assembly)
        {
            System.Type[] types = assembly.GetTypes();

            Dictionary<string, Namespace> namespacesByName = new Dictionary<string, Namespace>();
            Dictionary<KeyValuePair<Namespace, string>, Namespace> namespacesByParentAndName = new Dictionary<KeyValuePair<Namespace, string>, Namespace>();
            Namespace root = null;

            foreach (System.Type t in types)
            {
                Namespace ns = GetNamespace(namespacesByName, namespacesByParentAndName, t.Namespace);
                ns.Types.Add(SystemType.GetSystemType(t)/*.Clone()*/);
                root = ns;
            }

            Project proj = new Project();
            proj.Name = assembly.FullName;

            if (root == null) { return proj; }

            while (root.ParentNamespace != null)
            {
                root = root.ParentNamespace;
            }

            proj.GlobalNamespace.Namespaces.AddRange(root.Namespaces);
            proj.GlobalNamespace.Types.AddRange(root.Types);

            return proj;
        }

        private Namespace GetNamespace(Dictionary<string, Namespace> namespacesByName, Dictionary<KeyValuePair<Namespace, string>, Namespace> namespacesByParentAndName, string namespaceName)
        {
            throw new NotImplementedException();

            //if (!namespacesByParentAndName.ContainsKey(new KeyValuePair<Namespace, string>(null, string.Empty)))
            //{
            //    namespacesByParentAndName[new KeyValuePair<Namespace, string>(null, string.Empty)] = root;
            //    namespacesByParentAndName[new KeyValuePair<Namespace, string>(root, string.Empty)] = root;
            //}

            //string[] names = namespaceName.Split(System.Type.Delimiter);
            //Namespace parent = GetNamespace(namespacesByName, namespacesByParentAndName, string.Empty);

            //foreach (string part in names)
            //{
            //    if (namespacesByParentAndName.ContainsKey(new KeyValuePair<Namespace, string>(parent, part)))
            //    {
            //        parent = namespacesByParentAndName[new KeyValuePair<Namespace, string>(parent, part)];
            //    }
            //    else
            //    {
            //        Namespace temp = new Namespace();
            //        temp.Name = part;
            //        temp.ParentNamespace = parent;
            //        namespacesByParentAndName[new KeyValuePair<Namespace,string>(parent, part)] = temp;
            //        parent = temp;
            //    }
            //}
        }
    }
}
