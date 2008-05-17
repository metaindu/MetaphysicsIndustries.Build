using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class FieldElementSection : ElementSection<Field>
        //where TParent : Build.Type//, new()
    {
        public FieldElementSection(ICollectionValueManager<Field> valueManager)
            : base(valueManager, new FieldMenuItemSource())
        {
        }
        
        public override string ContentClassName
        {
            get { return "Field"; }
        }

        //public override ItemAdderBase[] GetMenuItems()
        //{
        //    List<ItemAdderBase> list = new List<ItemAdderBase>(base.GetMenuItems());
        //    list.Add(new FieldSectionItemAdder(ValueManager));
        //    return list.ToArray();
        //}
    }
}
