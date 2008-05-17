using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class MethodElementSection : MethodElementSectionBase<Method>
        //where TParent : Build.Type//, new()
    {
        public MethodElementSection(ICollectionValueManager<Method> valueManager)
            : base(valueManager, new MethodMenuItemSource())
        {
        }

        public override string ContentClassName
        {
            get { return "Method"; }
        }

        //public override ItemAdderBase[] GetMenuItems()
        //{
        //    List<ItemAdderBase> list = new List<ItemAdderBase>(base.GetMenuItems());
        //    list.Add(new MethodSectionItemAdder(ValueManager));
        //    return list.ToArray();
        //}
    }
}
