using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class InterlinkingElementSection : ElementSection<Interlinking>
    {
        public InterlinkingElementSection(ICollectionValueManager<Interlinking> valueManager)
            : base(valueManager, new InterlinkingMenuItemSource())
        {
        }

        public override string ContentClassName
        {
            get { return "Interlinking"; }
        }

        //public override ItemAdderBase[] GetMenuItems()
        //{
        //    List<ItemAdderBase> list = new List<ItemAdderBase>(base.GetMenuItems());
        //    list.Add(new InterlinkingSectionItemAdder(ValueManager));
        //    return list.ToArray();
        //}
    }
}
