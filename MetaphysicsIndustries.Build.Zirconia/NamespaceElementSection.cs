using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class NamespaceElementSection : ElementSection<Namespace>
    {
        public NamespaceElementSection(ICollectionValueManager<Namespace> valueManager)
            : base(valueManager, new NamespaceMenuItemSource())
        {
        }

        public override string ContentClassName
        {
            get { return "Namespace"; }
        }

        //public override ItemAdderBase[] GetMenuItems()
        //{
        //    List<ItemAdderBase> list = new List<ItemAdderBase>(base.GetMenuItems());
        //    list.Add(new NamespaceSectionItemAdder(ValueManager));
        //    return list.ToArray();
        //}
    }
}
