using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class LocalVarElementSection : VariableElementSection<LocalVar>
        //where TParent : Method//, new()
    {
        public LocalVarElementSection(ICollectionValueManager<LocalVar> valueManager)
            : base(valueManager, new LocalVarMenuItemSource())
        {
        }

        public override string ContentClassName
        {
            get { return "Local Variable"; }
        }

        //public override ItemAdderBase[] GetMenuItems()
        //{
        //    List<ItemAdderBase> list = new List<ItemAdderBase>(base.GetMenuItems());
        //    list.Add(new LocalVarSectionItemAdder(ValueManager));
        //    return list.ToArray();
        //}
    }
}
