using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class PropertyElementSection : ElementSection<Property>
        //where TParent : Build.Type//, new()
    {
        public PropertyElementSection(ICollectionValueManager<Property> valueManager)//, InfoManager<Property> infoManager)
            : base(valueManager, new PropertyMenuItemSource())
        {

        }



        public override string ContentClassName
        {
            get { return "Property"; }
        }

        //public override ItemAdderBase[] GetMenuItems()
        //{
        //    List<ItemAdderBase> list = new List<ItemAdderBase>();
        //    list.Add(new PropertySectionItemAdder(ValueManager));
        //    return list.ToArray();
        //} 
    }
}
