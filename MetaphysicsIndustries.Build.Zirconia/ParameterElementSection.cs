using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ParameterElementSection : VariableElementSection<Parameter>
        //where TParent : Method//, new()
    {
        public ParameterElementSection(ICollectionValueManager<Parameter> valueManager)
            : base(valueManager, new ParameterMenuItemSource())
        {
        }

        public override string ContentClassName
        {
            get { return "Parameter"; }
        }

        //public override ItemAdderBase[] GetMenuItems()
        //{
        //    List<ItemAdderBase> list = new List<ItemAdderBase>(base.GetMenuItems());
        //    list.Add(new ParameterSectionItemAdder(ValueManager));
        //    return list.ToArray();
        //}
    }
}
