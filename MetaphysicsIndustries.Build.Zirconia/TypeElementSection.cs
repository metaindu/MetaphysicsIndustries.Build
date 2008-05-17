using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class TypeElementSection : ElementSection<Build.Type>
    {
        public TypeElementSection(ICollectionValueManager<Build.Type> valueManager)
            : base(valueManager, new TypeMenuItemSource())
        {
        }

        public override string ContentClassName
        {
            get { return "Type"; }
        }

        //public override ItemAdderBase[] GetMenuItems()
        //{
        //    List<ItemAdderBase> list = new List<ItemAdderBase>(base.GetMenuItems());
        //    list.Add(new ClassSectionItemAdder(ValueManager));
        //    list.Add(new InterfaceSectionItemAdder(ValueManager));
        //    list.Add(new ValueTypeSectionItemAdder(ValueManager));
        //    list.Add(new EnumTypeSectionItemAdder(ValueManager));
        //    return list.ToArray();
        //}
    }
}
