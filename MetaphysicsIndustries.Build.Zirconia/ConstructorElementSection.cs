using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ConstructorElementSection : MethodElementSectionBase<Constructor>
        //where TParent : Build.Type//, new()
    {
        public ConstructorElementSection(ICollectionValueManager<Constructor> valueManager)
            : base(valueManager, new ConstructorMenuItemSource())
        {
        }

        public override string ContentClassName
        {
            get { return "Constructor"; }
        }

        //public override ItemAdderBase[] GetMenuItems()
        //{
        //    List<ItemAdderBase> list = new List<ItemAdderBase>(base.GetMenuItems());
        //    list.Add(new ConstructorSectionItemAdder(ValueManager));
        //    return list.ToArray();
        //}
    }
}
